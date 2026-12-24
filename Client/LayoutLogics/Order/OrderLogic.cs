using Client.Network.Socket;
using Client.Network.Orders;
using Client.Security;
using Shared.Constants;
using Shared.DTOs.Order;
using Shared.Enums;

namespace Client.LayoutLogics.Order;

// Một dòng món trong giỏ hàng TRƯỚC khi gửi lên Server.
// Giá/tên chỉ dùng để hiển thị tạm tính; Server sẽ tự tra lại giá thật khi tạo order.
public sealed record OrderLine(int MenuItemId, string Name, decimal UnitPrice, int Quantity, string? Note)
{
    public decimal Subtotal => UnitPrice * Quantity;
}

// Kết quả gửi đơn trả về cho Layout hiển thị.
public readonly record struct SubmitOrderResult(bool Ok, bool Queued, string? Error);

// Logic màn hình gọi món: giữ giỏ hàng cục bộ, kiểm tra sớm, rồi gửi qua OrderSender (kênh TCP).
// OrderSender đã lo việc lưu-trước-khi-gửi và tự gửi bù khi mất mạng (xem Client/Network/Orders/OrderSender.cs).
//
// LƯU Ý: OrderRejected được OrderSender gọi từ luồng nền (có thể xảy ra SAU khi SubmitAsync
// đã trả về Queued, lúc order được gửi bù) -> UI phải dùng Control.BeginInvoke khi lắng nghe.
public sealed class OrderLogic : IDisposable
{
    private readonly object _lock = new();
    private readonly List<OrderLine> _lines = new();
    private OrderSender? _sender;

    // Bàn đang gọi món cho; Layout gán khi mở màn hình (vd. từ TableLayout truyền sang).
    public int? ExpectedOrderId { get; set; }
    public int TableId { get; set; }

    // Server bị từ chối đơn đã gửi bù (xem lý do kèm theo). Gọi từ luồng nền.
    public event Action<CreateOrderRequest, string>? OrderRejected;

    // Số đơn đang chờ gửi (Layout có thể hiển thị "đang gửi..."). Gọi từ luồng nền.
    public event Action<int>? PendingCountChanged;

    // Khớp RoutingRules.CanCreateOrder phía Server (Server vẫn kiểm tra lại, đây chỉ để ẩn/hiện nút).
    public static bool CanSubmit => SessionManager.Role is UserRole.Waiter or UserRole.Admin or UserRole.Manager;

    // ===================== Vòng đời =====================
    public void Start()
    {
        if (_sender is not null) return;
        _sender = SocketManager.Orders;
        _sender.OrderRejected += OnOrderRejected;
        _sender.PendingCountChanged += OnPendingCountChanged;
    }

    public void Dispose()
    {
        if (_sender is null) return;
        _sender.OrderRejected -= OnOrderRejected;
        _sender.PendingCountChanged -= OnPendingCountChanged;
        _sender = null;
    }

    private void OnOrderRejected(CreateOrderRequest request, string reason) => OrderRejected?.Invoke(request, reason);
    private void OnPendingCountChanged(int count) => PendingCountChanged?.Invoke(count);

    // ===================== Giỏ hàng =====================
    // Cùng MenuItemId + cùng ghi chú thì cộng dồn số lượng; khác ghi chú thì tách thành dòng riêng.
    public void AddOrUpdateItem(int menuItemId, string name, decimal unitPrice, int quantity, string? note = null)
    {
        note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        lock (_lock)
        {
            int i = _lines.FindIndex(l => l.MenuItemId == menuItemId && l.Note == note);
            if (i >= 0)
                _lines[i] = _lines[i] with { Quantity = _lines[i].Quantity + quantity };
            else
                _lines.Add(new OrderLine(menuItemId, name, unitPrice, quantity, note));
        }
    }

    public void ChangeQuantity(int menuItemId, string? note, int quantity)
    {
        lock (_lock)
        {
            int i = _lines.FindIndex(l => l.MenuItemId == menuItemId && l.Note == note);
            if (i < 0) return;
            if (quantity <= 0) _lines.RemoveAt(i);
            else _lines[i] = _lines[i] with { Quantity = quantity };
        }
    }

    public void RemoveItem(int menuItemId, string? note)
    {
        lock (_lock) _lines.RemoveAll(l => l.MenuItemId == menuItemId && l.Note == note);
    }

    public void ClearCart()
    {
        lock (_lock) _lines.Clear();
    }

    // Bản chụp bất biến, an toàn gọi từ luồng UI.
    public IReadOnlyList<OrderLine> GetLines()
    {
        lock (_lock) return _lines.ToList();
    }

    public decimal Total()
    {
        lock (_lock) return _lines.Sum(l => l.Subtotal);
    }

    // ===================== Gửi đơn =====================
    public async Task<SubmitOrderResult> SubmitAsync(CancellationToken ct = default)
    {
        if (_sender is null) return new SubmitOrderResult(false, false, "Màn hình chưa khởi động.");
        if (!CanSubmit) return new SubmitOrderResult(false, false, "Bạn không có quyền gửi order.");
        if (TableId <= 0) return new SubmitOrderResult(false, false, "Chưa chọn bàn.");

        List<OrderLine> lines = (List<OrderLine>)GetLines();
        if (lines.Count == 0)
            return new SubmitOrderResult(false, false, "Chưa chọn món nào.");
        if (lines.Count > OrderLimits.MaxItemsPerOrder)
            return new SubmitOrderResult(false, false, $"Chỉ được tối đa {OrderLimits.MaxItemsPerOrder} dòng món mỗi lần gửi.");
        if (lines.Any(l => l.Quantity is < 1 or > OrderLimits.MaxQuantity))
            return new SubmitOrderResult(false, false, $"Số lượng mỗi món phải từ 1 đến {OrderLimits.MaxQuantity}.");
        if (lines.Any(l => l.Note?.Length > OrderLimits.MaxNoteLength))
            return new SubmitOrderResult(false, false, $"Ghi chú tối đa {OrderLimits.MaxNoteLength} ký tự.");

        var request = new CreateOrderRequest(
            TableId,
            lines.Select(l => new OrderRequest(l.MenuItemId, l.Quantity, l.Note, l.UnitPrice)).ToList(), ExpectedOrderId);

        SubmitResult result;
        try
        {
            result = await _sender.SubmitAsync(request, ct);
        }
        catch (OperationCanceledException)
        {
            return new SubmitOrderResult(false, false, "Đã hủy.");
        }

        return result switch
        {
            // Đã lưu xuống đĩa và (có thể) đã gửi xong -> xóa giỏ, dữ liệu không mất dù mất mạng giữa chừng.
            SubmitResult.Sent => ClearAndReturn(new SubmitOrderResult(true, false, null)),
            SubmitResult.Queued => ClearAndReturn(new SubmitOrderResult(true, true, "Chưa gửi được, sẽ tự gửi khi có mạng.")),
            
            // Bị Server từ chối ngay (món hết, sai quyền...): giữ nguyên giỏ.
            _ => new SubmitOrderResult(false, false, "Order bị từ chối. Vui lòng kiểm tra lại món."),
        };
    }

    private SubmitOrderResult ClearAndReturn(SubmitOrderResult result)
    {
        ClearCart();
        return result;
    }
}
