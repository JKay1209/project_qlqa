namespace Shared.DTOs.Menu;

// Khuyến mãi giảm %. Thời gian là UTC.
// Áp dụng cho: một món (MenuItemId) HOẶC một danh mục (CategoryId) HOẶC cả thực đơn (cả hai null).
// Nhiều khuyến mãi cùng khớp một món: lấy mức giảm cao nhất (không cộng dồn).
// Dùng chung cho PROMO_ADD / PROMO_UPDATE (Id = 0 khi thêm). TargetName do Server điền khi đọc.
public sealed record PromotionDto(
    int Id, string Name, int DiscountPercent,
    DateTime StartDate, DateTime EndDate, bool IsActive,
    int? CategoryId = null, int? MenuItemId = null, string? TargetName = null);