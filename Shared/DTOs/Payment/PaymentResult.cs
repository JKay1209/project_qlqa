namespace Shared.DTOs.Payment;

// Kết quả thanh toán Server trả về. Change = tiền thối (chỉ có với tiền mặt).
public sealed record PaymentResult(bool Success, decimal Change, string? Message, int PaymentId = 0);