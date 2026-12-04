using Shared.Enums;

namespace Shared.DTOs.Payment;

// Server đẩy cho các máy nhân viên (qua socket, lệnh PAYMENT_DONE) khi một order vừa thanh toán xong.
// PaidAt là UTC. Amount là tổng tiền order (tiền thối không tính).
public sealed record PaymentCompletedEvent(
    int OrderId,
    int TableId,
    PaymentMethod Method,
    decimal Amount,
    DateTime PaidAt);