namespace Shared.DTOs.Order;

// Một dòng món Client gửi lên khi tạo order. Giá và tên do Server lấy từ CSDL.
public sealed record OrderRequest(int MenuItemId, int Quantity, string? Note = null, decimal? ExpectedUnitPrice = null);
