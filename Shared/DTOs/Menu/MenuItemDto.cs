using Shared.Pricing;

namespace Shared.DTOs.Menu;

// DiscountPercent: % khuyến mãi đang áp dụng (0 = không giảm). FinalPrice = giá sau giảm.
public sealed record MenuItemDto(
    int Id, int CategoryId, string Name, decimal Price, bool Available,
    string? Description = null, string? ImageUrl = null, int DiscountPercent = 0)
{
    public decimal FinalPrice => Discount.Apply(Price, DiscountPercent);
}