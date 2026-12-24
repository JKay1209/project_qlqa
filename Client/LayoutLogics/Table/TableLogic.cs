using Client.Network.Socket;
using Client.Network.Sockets;
using Client.Security;
using Shared.DTOs.Order;
using Shared.DTOs.Table;
using Shared.Enums;

namespace Client.LayoutLogics.Table;

// ===================== Model hiển thị =====================

// Một ô bàn trên sơ đồ.
internal sealed record TableCardInfo(
    int Id, string Name, int Seats, TableStatus Status,
    int? OpenOrderId, decimal OpenTotal,
    bool IsLocked, bool IsLockedByMe, int? LockedByUserId);

// Một dòng món trong order đang mở của bàn, dùng để người dùng chọn khi tách bàn.
internal sealed record TableOrderLine(
    int DetailId, int MenuItemId, string Name, int Quantity, decimal UnitPrice, ItemStatus Status, string? Note)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

// Logic sơ đồ bàn: danh sách bàn, order đang mở, khóa bàn, gộp bàn, tách bàn.
// Layout chỉ gọi hàm và hiển thị, không try/catch.
// Changed / LocksChanged được gọi từ luồng nền -> UI phải dùng Control.BeginInvoke.
internal sealed class TableLogic : IDisposable
{
    private readonly object _gate = new();
    private Dictionary<int, TableDto> _tables = new();
    private Dictionary<int, OrderDto> _openOrders = new();   // key = TableId, chỉ order đang mở (khác Paid/Cancelled)
    private List<TableLockDto> _locks = [];
    private RealtimeConnection? _rt;

    // Sơ đồ bàn / order vừa đổi (tải lại, trạng thái bàn đổi, gộp/tách xong) -> UI vẽ lại.
    public event Action? Changed;

    // Chỉ riêng danh sách khóa đổi (vẽ icon khóa nhanh, không cần vẽ lại cả sơ đồ).
    public event Action? LocksChanged;

    // Khớp RoutingRules.CanMergeSplit phía Server (Server vẫn kiểm tra lại).
    public static bool CanMergeSplit(UserRole role)
        => role is UserRole.Waiter or UserRole.Cashier or UserRole.Admin or UserRole.Manager;

    // ===================== Vòng đời =====================
    public void Start()
    {
        if (_rt is not null) return;
        _rt = SocketManager.Realtime;
        _rt.TablesLoaded += OnTablesLoaded;
        _rt.OrdersLoaded += OnOrdersLoaded;
        _rt.ItemStatusChanged += OnItemStatusChanged;
        _rt.TableStatusChanged += OnTableStatusChanged;
        _rt.TableLocksChanged += OnLocksChanged;
        _rt.RefreshRequested += OnRefreshRequested;
        _ = _rt.RequestSyncAsync();   // mở màn hình giữa chừng vẫn có đủ dữ liệu
    }

    public void Dispose()
    {
        if (_rt is null) return;
        _rt.TablesLoaded -= OnTablesLoaded;
        _rt.OrdersLoaded -= OnOrdersLoaded;
        _rt.ItemStatusChanged -= OnItemStatusChanged;
        _rt.TableStatusChanged -= OnTableStatusChanged;
        _rt.TableLocksChanged -= OnLocksChanged;
        _rt.RefreshRequested -= OnRefreshRequested;
        _rt = null;
    }

    // ===================== Đọc dữ liệu (cho UI) =====================

    // Bản chụp bất biến, an toàn gọi từ luồng UI.
    public IReadOnlyList<TableCardInfo> GetTableCards()
    {
        int myUserId = SessionManager.UserId;

        lock (_gate)
        {
            var now = DateTime.UtcNow;
            var lockByTable = _locks.Where(l => l.ExpiresAt > now).ToDictionary(l => l.TableId);

            return _tables.Values.OrderBy(t => t.Id).Select(t =>
            {
                _openOrders.TryGetValue(t.Id, out var order);
                lockByTable.TryGetValue(t.Id, out var held);

                return new TableCardInfo(
                    t.Id, t.Name, t.Seats, t.Status,
                    order?.Id, order?.Total ?? 0m,
                    IsLocked: held is not null,
                    IsLockedByMe: held is not null && held.HolderUserId == myUserId,
                    LockedByUserId: held?.HolderUserId);
            }).ToList();
        }
    }

    public int? GetOpenOrderId(int tableId)
    {
        lock (_gate) return _openOrders.TryGetValue(tableId, out var o) ? o.Id : null;
    }

    public TableDto? FindTable(int tableId)
    {
        lock (_gate) return _tables.GetValueOrDefault(tableId);
    }

    public bool HasOpenOrder(int tableId)
    {
        lock (_gate) return _openOrders.ContainsKey(tableId);
    }

    // Các dòng món còn phục vụ được (chưa hủy) của order đang mở tại 1 bàn — danh sách để chọn tách.
    public IReadOnlyList<TableOrderLine> GetSplittableLines(int tableId)
    {
        lock (_gate)
        {
            if (!_openOrders.TryGetValue(tableId, out var order)) return [];

            return order.Items
                .Where(i => i.Status != ItemStatus.Cancelled)
                .Select(i => new TableOrderLine(i.DetailId, i.MenuItemId, i.Name, i.Quantity, i.UnitPrice, i.Status, i.Note))
                .ToList();
        }
    }

    // ===================== Khóa bàn (giữ trong lúc mở dialog gộp/tách) =====================
    public Task<(bool Ok, string? Error)> LockAsync(IEnumerable<int> tableIds, CancellationToken ct = default)
    {
        if (_rt is null) return Fail("Sơ đồ bàn chưa khởi động.");
        return Guard(() => _rt.LockTablesAsync(tableIds, ct));
    }

    public Task<(bool Ok, string? Error)> UnlockAsync(IEnumerable<int> tableIds, CancellationToken ct = default)
    {
        if (_rt is null) return Fail("Sơ đồ bàn chưa khởi động.");
        return Guard(() => _rt.UnlockTablesAsync(tableIds, ct));
    }

    // ===================== Gộp bàn =====================
    // Chuyển toàn bộ món/order của sourceId sang targetId; sourceId về Trống (nếu targetId đang có order)
    // hoặc nhận nguyên order (nếu targetId đang trống). Server tự quyết, Client chỉ kiểm tra sớm.
    public async Task<(bool Ok, string? Error)> MergeAsync(int sourceId, int targetId, CancellationToken ct = default)
    {
        if (_rt is null) return (false, "Sơ đồ bàn chưa khởi động.");
        if (!CanMergeSplit(SessionManager.Role)) return (false, "Bạn không có quyền gộp bàn.");
        if (sourceId == targetId) return (false, "Phải chọn hai bàn khác nhau.");

        var source = FindTable(sourceId);
        var target = FindTable(targetId);
        if (source is null || target is null) return (false, "Bàn không tồn tại.");
        if (source.Status != TableStatus.Occupied)
            return (false, "Bàn nguồn phải đang có khách mới gộp được.");
        if (target.Status is not (TableStatus.Occupied or TableStatus.Free))
            return (false, "Bàn đích không thể nhận gộp.");

        return await Guard(() => _rt.MergeTablesAsync(sourceId, targetId, ct));
    }

    // ===================== Tách bàn =====================
    // Chuyển các dòng món (detailIds) từ order đang mở của sourceId sang 1 order MỚI ở targetId
    // (targetId phải đang trống và chưa có order).
    public async Task<(bool Ok, string? Error)> SplitAsync(
        int sourceId, int targetId, IReadOnlyCollection<int> detailIds, CancellationToken ct = default)
    {
        if (_rt is null) return (false, "Sơ đồ bàn chưa khởi động.");
        if (!CanMergeSplit(SessionManager.Role)) return (false, "Bạn không có quyền tách bàn.");
        if (sourceId == targetId) return (false, "Phải chọn hai bàn khác nhau.");
        if (detailIds.Count is 0 or > 100) return (false, "Hãy chọn từ 1 đến 100 món để tách.");

        var source = FindTable(sourceId);
        var target = FindTable(targetId);
        if (source is null || target is null) return (false, "Bàn không tồn tại.");
        if (source.Status != TableStatus.Occupied)
            return (false, "Bàn nguồn phải đang có khách mới tách được.");
        if (target.Status != TableStatus.Free)
            return (false, "Bàn đích phải đang trống.");

        var lines = GetSplittableLines(sourceId);
        var validIds = lines.Select(l => l.DetailId).ToHashSet();
        if (!detailIds.All(validIds.Contains))
            return (false, "Có món không thuộc order đang mở của bàn nguồn.");

        return await Guard(() => _rt.SplitTableAsync(sourceId, targetId, detailIds, ct));
    }

    // ===================== Xử lý sự kiện realtime =====================
    private void OnTablesLoaded(List<TableDto> tables)
    {
        lock (_gate) _tables = tables.ToDictionary(t => t.Id);
        Changed?.Invoke();
    }

    // Snapshot order: chỉ giữ order đang mở (khác Paid/Cancelled), 1 bàn tối đa 1 order mở.
    private void OnOrdersLoaded(List<OrderDto> orders)
    {
        lock (_gate)
            _openOrders = orders
                .Where(o => o.Status is not (OrderStatus.Paid or OrderStatus.Cancelled))
                .GroupBy(o => o.TableId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(o => o.Id).First());
        Changed?.Invoke();
    }

    private void OnItemStatusChanged(ItemStatusChangedEvent change)
    {
        lock (_gate)
        {
            var order = _openOrders.Values.FirstOrDefault(o => o.Id == change.OrderId);
            if (order is null || change.DetailIds is null) return;
            _openOrders[order.TableId] = order with
            {
                Items = order.Items.Select(i => change.DetailIds.Contains(i.DetailId)
                    ? i with { Status = change.NewStatus } : i).ToList()
            };
        }
        Changed?.Invoke();
    }

    private void OnTableStatusChanged(TableChangedEvent e)
    {
        lock (_gate)
        {
            if (_tables.TryGetValue(e.TableId, out var t))
                _tables[e.TableId] = t with { Status = e.NewStatus };
        }
        Changed?.Invoke();
    }

    private void OnLocksChanged(List<TableLockDto> locks)
    {
        lock (_gate) _locks = locks;
        LocksChanged?.Invoke();
    }

    // Server báo sơ đồ bàn vừa bị đổi (gộp/tách/thanh toán...) -> RealtimeConnection tự SYNC lại,
    // kết quả sẽ tới qua TablesLoaded/OrdersLoaded. Báo UI biết ngay để hiện trạng thái "đang cập nhật".
    private void OnRefreshRequested() => Changed?.Invoke();

    // ===================== Helper =====================
    private static Task<(bool Ok, string? Error)> Fail(string error)
        => Task.FromResult<(bool, string?)>((false, error));

    private static async Task<(bool Ok, string? Error)> Guard(Func<Task<(bool Ok, string? Error)>> call)
    {
        try { return await call(); }
        catch (OperationCanceledException) { return (false, "Đã hủy."); }
    }
}
