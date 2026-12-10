using Shared.Enums;

namespace Shared.DTOs.Payment;

// Một dòng trên hóa đơn (các dòng cùng món + giá + ghi chú đã được gộp lại).
public sealed record InvoiceLineDto(string Name, int Quantity, decimal UnitPrice, string? Note)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

// Hóa đơn của một order. Dùng cho cả xem trước khi thanh toán lẫn in lại sau khi đã thanh toán.
// Thời gian là UTC
public sealed record InvoiceDto(
    int OrderId,
    int TableId,
    string TableName,
    string StaffName,                 // nhân viên tạo order
    DateTime CreatedAt,
    DateTime? PaidAt,
    OrderStatus Status,
    List<InvoiceLineDto> Lines,
    decimal Total,
    PaymentMethod? Method);           // null nếu chưa thanh toán

// Dữ liệu để Client vẽ mã VietQR: Payload là chuỗi EMVCo, Client chỉ việc encode thành ảnh QR.
public sealed record VietQrDto(
    string Payload,
    decimal Amount,
    string Content,                   // nội dung chuyển khoản
    string BankBin,
    string AccountNo,
    string AccountName);