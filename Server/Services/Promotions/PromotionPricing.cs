using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Server.Models.Entities;

namespace Server.Services.Promotions;

// Chọn khuyến mãi đang hiệu lực cho từng món. Dùng chung cho hiển thị thực đơn và tính giá order.
public static class PromotionPricing
{
    public static Task<List<Promotion>> LoadActiveAsync(RestaurantDbContext db, DateTime nowUtc, CancellationToken ct)
        => db.Promotions.AsNoTracking()
            .Where(p => p.IsActive && p.StartDate <= nowUtc && p.EndDate >= nowUtc)
            .ToListAsync(ct);

    // Nhiều khuyến mãi cùng khớp: lấy mức giảm cao nhất, không cộng dồn.
    public static int BestPercent(IEnumerable<Promotion> active, int menuItemId, int categoryId)
        => active.Where(p => p.MenuItemId == menuItemId
                          || p.CategoryId == categoryId
                          || (p.MenuItemId is null && p.CategoryId is null))
                 .Select(p => p.DiscountPercent)
                 .DefaultIfEmpty(0)
                 .Max();
}