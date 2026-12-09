using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Services.Payment;
using Shared.DTOs.Common;
using Shared.DTOs.Payment;
using Shared.Enums;

namespace Server.Controllers;

// API thanh toán (Task 22).
//   GET  /api/payments/order/{orderId}/invoice   hóa đơn (xem trước / in lại)
//   GET  /api/payments/order/{orderId}/vietqr    chuỗi VietQR để Client vẽ mã QR
//   POST /api/payments                           thanh toán tiền mặt / chuyển khoản
[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentController(PaymentService payments) : ControllerBase
{
    private const string Cashiers = "Admin,Manager,Cashier";

    // Phục vụ cũng xem được hóa đơn để đưa khách xem trước khi thanh toán.
    [HttpGet("order/{orderId:int}/invoice")]
    [Authorize(Roles = Cashiers + ",Waiter")]
    public Task<ActionResult<InvoiceDto>> GetInvoice(int orderId, CancellationToken ct)
        => Run(() => payments.GetInvoiceAsync(orderId, ct));

    [HttpGet("order/{orderId:int}/vietqr")]
    [Authorize(Roles = Cashiers)]
    public Task<ActionResult<VietQrDto>> GetVietQr(int orderId, CancellationToken ct)
        => Run(() => payments.GetVietQrAsync(orderId, ct));

    [HttpPost]
    [Authorize(Roles = Cashiers)]
    public Task<ActionResult<PaymentResult>> Pay([FromBody] PaymentRequest request, CancellationToken ct)
        => Run(() => payments.PayAsync(request, ct));

    // PaymentException -> mã HTTP + {"message": "..."} hiển thị.
    private async Task<ActionResult<T>> Run<T>(Func<Task<T>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (PaymentException ex)
        {
            var body = new ErrorResponse(ex.Message);
            return ex.Code switch
            {
                ErrorCode.NotFound => NotFound(body),
                ErrorCode.Conflict => Conflict(body),
                _ => BadRequest(body)
            };
        }
    }
}