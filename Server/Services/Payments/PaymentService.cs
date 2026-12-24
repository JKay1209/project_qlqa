using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Server.Config.Options;
using Server.Models.Database;
using Server.Models.Entities;
using Server.Network;
using Server.Network.Tcp;
using Shared.DTOs.Payment;
using Shared.DTOs.Table;
using Shared.Enums;

namespace Server.Services.Payment;

using PaymentEntity = Server.Models.Entities.Payment;

// Lỗi nghiệp vụ của thanh toán. Controller đổi Code thành mã HTTP tương ứng.
public sealed class PaymentException(ErrorCode code, string message) : Exception(message)
{
    public ErrorCode Code { get; } = code;
}

// Thanh toán: xem hóa đơn, tạo mã VietQR, ghi nhận thanh toán tiền mặt / chuyển khoản.
// Tiền một order = tổng (đơn giá x số lượng) của các món đã sử dụng
// Giá lấy từ CSDL, KHÔNG tin Client.
public sealed class PaymentService(
    RestaurantDbContext db,
    TcpSocketServer socket,
    TableLockManager locks,
    IOptions<VietQROptions> qrOptions,
    ILogger<PaymentService> logger)
{
    // ============================ Hóa đơn ============================
    public async Task<InvoiceDto> GetInvoiceAsync(int orderId, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails).ThenInclude(d => d.MenuItem)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, ct)
            ?? throw new PaymentException(ErrorCode.NotFound, "Order không tồn tại.");

        var lines = order.OrderDetails
            .Where(d => d.Status != ItemStatus.Cancelled)
            .GroupBy(d => (d.MenuItemId, d.UnitPrice, Note: d.Note ?? ""))
            .Select(g => new InvoiceLineDto(
                g.First().MenuItem.Name, g.Sum(d => d.Quantity), g.Key.UnitPrice,
                g.Key.Note.Length == 0 ? null : g.Key.Note))
            .OrderBy(l => l.Name)
            .ToList();

        var payment = order.Payments.OrderByDescending(p => p.PaidAt).FirstOrDefault();

        return new InvoiceDto(
            order.OrderId, order.TableId, order.Table.TableName, order.User.DisplayName,
            Utc(order.CreatedAt), order.PaidAt is { } paidAt ? Utc(paidAt) : null,
            order.Status, lines, lines.Sum(l => l.LineTotal), payment?.Method);
    }

    // ============================ VietQR ============================
    public async Task<VietQrDto> GetVietQrAsync(int orderId, CancellationToken ct)
    {
        var o = qrOptions.Value;
        if (!o.IsConfigured)
            throw new PaymentException(ErrorCode.InvalidRequest,
                "Quán chưa cấu hình tài khoản nhận tiền (mục VietQr trong appsettings.json).");

        var order = await LoadOrderForPaymentAsync(orderId, track: false, ct);
        decimal total = TotalOf(order);

        // Nội dung chuyển khoản gắn mã order để đối soát: "TT BAN 01 DH12" (đã bỏ dấu, tối đa 25 ký tự)
        string content = VietQrBuilder.SanitizeContent($"TT {order.Table.TableName} DH{order.OrderId}");

        try
        {
            string payload = VietQrBuilder.Build(o.BankBin, o.AccountNo, total, content);
            return new VietQrDto(payload, VietQrBuilder.ToVnd(total), content, o.BankBin.Trim(), o.AccountNo.Trim(), o.AccountName);
        }
        catch (ArgumentException ex)
        {
            // Sai cấu hình BIN / số tài khoản: báo rõ cho chủ quán thay vì lỗi 500
            logger.LogError(ex, "Cấu hình VietQr không hợp lệ.");
            throw new PaymentException(ErrorCode.InvalidRequest, ex.Message);
        }
    }

    // ============================ Thanh toán ============================
    // Cash: AmountPaid = tiền khách đưa (phải >= tổng), trả về tiền thối.
    // Transfer: thu ngân đã thấy tiền về tài khoản và bấm xác nhận; AmountPaid bỏ qua, ghi nhận đúng tổng tiền.
    public async Task<PaymentResult> PayAsync(PaymentRequest request, CancellationToken ct)
    {
        if (request.Method is not (PaymentMethod.Cash or PaymentMethod.Transfer))
            throw new PaymentException(ErrorCode.InvalidRequest, "Phương thức thanh toán chưa được hỗ trợ.");
        if (request.Method == PaymentMethod.Cash && request.AmountPaid is < 0 or > 100_000_000_000m)
            throw new PaymentException(ErrorCode.InvalidRequest, "Số tiền khách đưa không hợp lệ.");

        using var lease = await RestaurantGate.EnterAsync(ct);
        var phone = request.CustomerPhone?.Trim();
        if (!string.IsNullOrEmpty(phone) && !Rewards.ValidPhone(phone))
            throw new PaymentException(ErrorCode.InvalidRequest, "Số điện thoại cần 9–12 chữ số.");
        TableChangedEvent? tableChange = null;
        PaymentCompletedEvent? completed = null;
        PaymentResult result = null!;

        // Cấu hình DB có EnableRetryOnFailure nên transaction phải chạy trong execution strategy
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();   // chạy lại khi retry thì không dùng dữ liệu cũ
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var order = await LoadOrderForPaymentAsync(request.OrderId, track: true, ct);
            decimal total = TotalOf(order);

            if ((request.ExpectedTotal.HasValue && request.ExpectedTotal != total) ||
                (request.Method == PaymentMethod.Transfer && request.AmountPaid != total))
                throw new PaymentException(ErrorCode.Conflict, "Tổng tiền đã thay đổi. Hãy mở lại hóa đơn và kiểm tra số tiền thực nhận.");
            decimal change = 0;
            if (request.Method == PaymentMethod.Cash)
            {
                if (request.AmountPaid < total)
                    throw new PaymentException(ErrorCode.InvalidRequest,
                        $"Tiền khách đưa chưa đủ (còn thiếu {total - request.AmountPaid:N0} đ).");
                change = request.AmountPaid - total;
            }

            // Chốt order bằng 1 câu UPDATE có điều kiện: hai thu ngân bấm cùng lúc thì chỉ một người thành công
            DateTime now = DateTime.UtcNow;
            int closed = await db.Orders
                .Where(o => o.OrderId == order.OrderId
                    && o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, OrderStatus.Paid)
                    .SetProperty(o => o.PaidAt, now), ct);
            if (closed == 0)
                throw new PaymentException(ErrorCode.Conflict, "Order này vừa được thanh toán hoặc đã bị hủy.");

            var payment = new PaymentEntity
            {
                OrderId = order.OrderId,
                Amount = total,                       // doanh thu thực = tổng order (tiền thối không tính)
                Method = request.Method,
                PaidAt = now,
                Reference = request.Method == PaymentMethod.Transfer ? $"VIETQR-DH{order.OrderId}" : null
            };
            db.Payments.Add(payment);

            // Bàn về Trống nếu không còn order nào đang mở
            bool otherOpen = await db.Orders.AnyAsync(o => o.TableId == order.TableId
                && o.OrderId != order.OrderId
                && o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled, ct);
            tableChange = null;
            if (!otherOpen && order.Table.Status != TableStatus.Free)
            {
                order.Table.Status = TableStatus.Free;
                tableChange = new TableChangedEvent(order.TableId, TableStatus.Free);
            }

            await db.SaveChangesAsync(ct);
            if (!string.IsNullOrEmpty(phone))
            {
                var points = (long)decimal.Floor(total / 10000m);
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"INSERT INTO LoyaltyEntries (Phone, PaymentId, Points) VALUES ({phone}, {payment.PaymentId}, {points})", ct);
            }
            await tx.CommitAsync(ct);

            completed = new PaymentCompletedEvent(order.OrderId, order.TableId, request.Method, total, now);
            result = new PaymentResult(true, change, "Thanh toán thành công.", payment.PaymentId);
        });

        // Báo mọi máy nhân viên SAU khi đã commit: bàn trống + order này không còn "đang mở"
        if (tableChange is not null) socket.PublishTableStatus(tableChange);
        if (completed is not null) socket.PublishPaymentCompleted(completed);
        socket.PublishRefresh();

        logger.LogInformation("Order {OrderId} đã thanh toán ({Method}).", request.OrderId, request.Method);
        return result;
    }

    // ============================ helper ============================
    // Order phải còn mở, có món cần tính tiền và bàn không đang bị khóa (gộp/tách).
    private async Task<Order> LoadOrderForPaymentAsync(int orderId, bool track, CancellationToken ct)
    {
        IQueryable<Order> query = db.Orders
            .Include(o => o.Table)
            .Include(o => o.OrderDetails);
        if (!track) query = query.AsNoTracking();

        var order = await query.FirstOrDefaultAsync(o => o.OrderId == orderId, ct)
            ?? throw new PaymentException(ErrorCode.NotFound, "Order không tồn tại.");

        if (order.Status == OrderStatus.Paid)
            throw new PaymentException(ErrorCode.Conflict, "Order này đã được thanh toán.");
        if (order.Status == OrderStatus.Cancelled)
            throw new PaymentException(ErrorCode.Conflict, "Order này đã bị hủy.");
        if (TotalOf(order) <= 0)
            throw new PaymentException(ErrorCode.InvalidRequest, "Order không có món nào cần thanh toán.");

        if (locks.Snapshot().Any(l => l.TableId == order.TableId && l.ExpiresAt > DateTime.UtcNow))
            throw new PaymentException(ErrorCode.Conflict, "Bàn đang được nhân viên khác gộp/tách, hãy thử lại sau giây lát.");

        return order;
    }

    private static decimal TotalOf(Order order)
        => order.OrderDetails.Where(d => d.Status != ItemStatus.Cancelled).Sum(d => d.UnitPrice * d.Quantity);

    // Giá trị DateTime đọc từ SQL Server có Kind = Unspecified: gắn UTC để JSON ra có đuôi "Z".
    private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
}
