using Client.Network.Http;
using Client.Services;
using Shared.DTOs.Payment;
using Shared.Enums;
using System.Net;

namespace Client.LayoutLogics.Payment;

// Kết quả một thao tác gọi Server: thành công (Value) hoặc lỗi (Error).
// Uncertain = true: không biết Server đã xử lý hay chưa (hết giờ, mất mạng...), cần hỏi lại Server.
internal readonly record struct Result<T>(bool Ok, T? Value, string? Error, bool Uncertain = false)
{
    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Fail(string error, bool uncertain = false) => new(false, default, error, uncertain);
}

// Kết quả tính tiền khách đưa (thuần tính toán, không gọi mạng).
internal readonly record struct CashCalculation(bool Enough, decimal Change, decimal Shortfall);

// Luồng thanh toán phía Client, KHÔNG phụ thuộc giao diện:
//
//   1. GetInvoiceAsync     GET  /api/payments/order/{id}/invoice   xem hóa đơn (Server tính tiền từ CSDL)
//   2. GetVietQrAsync      GET  /api/payments/order/{id}/vietqr    lấy chuỗi VietQR (nếu chuyển khoản)
//   3. PayCashAsync /      POST /api/payments                      chốt thanh toán
//      ConfirmTransferAsync
//   4. Server commit xong -> đẩy qua socket: TABLE_STATUS + PAYMENT_DONE + REFRESH cho mọi máy nhân viên
//      (Realtime.PaymentCompleted, Realtime.TableStatusChanged), nên máy khác tự cập nhật.
//
// Lệnh thanh toán an toàn khi gửi lại: Server chốt order bằng 1 UPDATE có điều kiện, order đã Paid thì trả
// 409. Vì vậy nếu mất kết nối giữa chừng, Client hỏi lại hóa đơn để biết lần trước đã thành công hay chưa
// (ReconcileAsync).

internal sealed class PaymentLogic
{
    public string? CustomerPhone { get; set; }
    public decimal? ExpectedTotal { get; set; }
    private readonly PaymentService _payments = new();

    // Khớp [Authorize] của PaymentController.
    public static bool CanPay(UserRole role) => role is UserRole.Admin or UserRole.Manager or UserRole.Cashier;

    // ============================ Tính toán thuần ============================
    // Khách đưa >= tổng thì có tiền thối, ngược lại báo số còn thiếu. Số tiền luôn tính theo đồng.
    public static CashCalculation CalculateCash(decimal total, decimal tendered)
    {
        total = RoundVnd(total);
        tendered = RoundVnd(tendered);
        return tendered >= total
            ? new CashCalculation(true, tendered - total, 0)
            : new CashCalculation(false, 0, total - tendered);
    }

    public static decimal RoundVnd(decimal amount) => Math.Round(amount, 0, MidpointRounding.AwayFromZero);

    // ============================ Gọi Server ============================
    public Task<Result<InvoiceDto>> GetInvoiceAsync(int orderId, CancellationToken ct = default)
        => RunAsync(() => _payments.GetInvoiceAsync(orderId, ct));

    public Task<Result<VietQrDto>> GetVietQrAsync(int orderId, CancellationToken ct = default)
        => RunAsync(() => _payments.GetVietQrAsync(orderId, ct));

    // Tiền mặt: amountPaid = số tiền khách đưa (Server tự tính tiền thối).
    public Task<Result<PaymentResult>> PayCashAsync(int orderId, decimal amountPaid, CancellationToken ct = default)
        => PayAsync(orderId, PaymentMethod.Cash, amountPaid, ct);

    // VietQR: thu ngân đã thấy tiền về tài khoản. Server đối chiếu số tiền đã xác nhận.
    public Task<Result<PaymentResult>> ConfirmTransferAsync(int orderId, decimal total, CancellationToken ct = default)
        => PayAsync(orderId, PaymentMethod.Transfer, total, ct);

    private async Task<Result<PaymentResult>> PayAsync(int orderId, PaymentMethod method, decimal amount, CancellationToken ct)
    {
        if (method == PaymentMethod.Cash && amount < 0)
            return Result<PaymentResult>.Fail("Số tiền khách đưa không hợp lệ.");

        var result = await RunAsync(() => _payments.PayAsync(new PaymentRequest(orderId, method, amount, ExpectedTotal, CustomerPhone), ct));
        if (result.Ok || !result.Uncertain)
            return result;

        return await ReconcileAsync(orderId, method, amount, result);
    }

    //   - Đã TT bằng đúng phương thức: coi như thành công (response bị mất giữa đường).
    //   - Chưa TT: lần gửi trước chưa tới Server, giữ nguyên lỗi để thu ngân bấm lại.
    //   - Không hỏi lại được (vẫn mất mạng): báo rõ là chưa biết kết quả, KHÔNG được khẳng định thất bại.
    private async Task<Result<PaymentResult>> ReconcileAsync(
        int orderId, PaymentMethod method, decimal amount, Result<PaymentResult> original)
    {
        var check = await GetInvoiceAsync(orderId);

        if (!check.Ok)
            return Result<PaymentResult>.Fail(
                "Chưa biết order đã được thanh toán hay chưa (mất kết nối tới server). " +
                "Hãy kiểm tra lại danh sách order trước khi thu tiền lần nữa.", uncertain: true);

        var invoice = check.Value!;
        if (invoice.Status == OrderStatus.Paid && invoice.Method == method)
        {
            // Tiền thối chỉ tính lại được từ số tiền khách đưa lần này
            decimal change = method == PaymentMethod.Cash ? Math.Max(0, RoundVnd(amount) - RoundVnd(invoice.Total)) : 0;
            return Result<PaymentResult>.Success(
                new PaymentResult(true, change, "Order đã được ghi nhận thanh toán (xác nhận lại sau khi mất kết nối)."));
        }

        return original with { Uncertain = false };
    }

    // ============================ Chuyển lỗi mạng thành thông báo ============================
    private static async Task<Result<T>> RunAsync<T>(Func<Task<T>> call)
    {
        try
        {
            return Result<T>.Success(await call());
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            return Result<T>.Fail("Phiên đăng nhập đã hết hạn, hãy đăng nhập lại.");
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            return Result<T>.Fail("Tài khoản của bạn không có quyền thực hiện thao tác này.");
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            // 409: order đã thanh toán/hủy/bàn đang bị khóa. 
            return Result<T>.Fail(ex.Message, uncertain: true);
        }
        catch (ApiException ex)
        {
            return Result<T>.Fail(ex.Message);   
        }
        catch (ApiTimeoutException)
        {
            return Result<T>.Fail("Hết thời gian chờ server.", uncertain: true);
        }
        catch (ApiConnectionException)
        {
            return Result<T>.Fail("Không kết nối được tới server. Server đã bật chưa?", uncertain: true);
        }
        catch (OperationCanceledException)
        {
            return Result<T>.Fail("Đã hủy.");
        }
    }
}
