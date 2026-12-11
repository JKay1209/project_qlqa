namespace Server.Models.Entities;

// Khuyến mãi giảm %. CategoryId / MenuItemId đều null = áp dụng cho cả thực đơn.
public class Promotion
{
    public int PromotionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
    public DateTime StartDate { get; set; }          // UTC
    public DateTime EndDate { get; set; }            // UTC
    public bool IsActive { get; set; } = true;

    public int? CategoryId { get; set; }
    public int? MenuItemId { get; set; }

    public Category? Category { get; set; }
    public MenuItem? MenuItem { get; set; }
}