using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Server.Models.Entities;
using Server.Network.Menu;
using Server.Network.Routing;
using Server.Repositories;
using Server.Services.Promotions;
using Shared.Constants;
using Shared.DTOs.Menu;

namespace Server.Services.Menu;

// CRUD thực đơn / danh mục / khuyến mãi cho Socket Server.
// Singleton; mỗi yêu cầu một scope riêng cho DbContext. Router chạy tuần tự nên kiểm-tra-rồi-ghi không bị đua.
public sealed class MenuBackend(IServiceScopeFactory scopes) : IMenuBackend
{
    // ============================ Đọc ============================
    public async Task<MenuDto> GetMenuAsync(MenuQueryRequest q, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<MenuRepository>();
        var db = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        string? keyword = string.IsNullOrWhiteSpace(q.Search) ? null : q.Search.Trim();
        var categories = await repo.GetCategoriesAsync(ct);
        var items = await repo.GetItemsAsync(q.CategoryId, keyword, q.OnlyAvailable, ct);
        var promos = await PromotionPricing.LoadActiveAsync(db, DateTime.UtcNow, ct);

        return new MenuDto(
            categories.Select(c => new CategoryDto(c.CategoryId, c.Name)).ToList(),
            items.Select(m => new MenuItemDto(
                m.MenuItemId, m.CategoryId, m.Name, m.Price, m.IsAvailable, m.Description, m.ImageUrl,
                PromotionPricing.BestPercent(promos, m.MenuItemId, m.CategoryId))).ToList());
    }

    public async Task<List<PromotionDto>> GetPromotionsAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = Db(scope);

        var list = await db.Promotions.AsNoTracking()
            .Include(p => p.Category).Include(p => p.MenuItem)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync(ct);

        return list.Select(p => new PromotionDto(
            p.PromotionId, p.Name, p.DiscountPercent, Utc(p.StartDate), Utc(p.EndDate), p.IsActive,
            p.CategoryId, p.MenuItemId,
            p.MenuItem?.Name ?? p.Category?.Name ?? "Toàn thực đơn")).ToList();
    }

    // ============================ Món ============================
    public async Task SaveItemAsync(SaveMenuItemRequest r, bool create, CancellationToken ct)
    {
        string name = RequireName(r.Name, "Tên món");
        if (r.Price <= 0 || r.Price > MenuLimits.MaxPrice)
            throw new RouteRejectedException($"Giá phải lớn hơn 0 và không quá {MenuLimits.MaxPrice:N0}.");

        string? description = Trim(r.Description);
        string? imageUrl = Trim(r.ImageUrl);
        if (description?.Length > MenuLimits.MaxDescriptionLength)
            throw new RouteRejectedException($"Mô tả tối đa {MenuLimits.MaxDescriptionLength} ký tự.");
        if (imageUrl?.Length > MenuLimits.MaxImageUrlLength)
            throw new RouteRejectedException($"Đường dẫn ảnh tối đa {MenuLimits.MaxImageUrlLength} ký tự.");

        using var scope = scopes.CreateScope();
        var db = Db(scope);

        if (!await db.Categories.AnyAsync(c => c.CategoryId == r.CategoryId, ct))
            throw new RouteRejectedException("Danh mục không tồn tại.");

        int excludeId = create ? 0 : r.Id;
        if (await db.MenuItems.AnyAsync(m => m.CategoryId == r.CategoryId && m.Name == name
                                             && m.MenuItemId != excludeId, ct))
            throw new RouteRejectedException("Danh mục này đã có món cùng tên.");

        MenuItem item;
        if (create)
        {
            item = new MenuItem();
            db.MenuItems.Add(item);
        }
        else
        {
            item = await db.MenuItems.FirstOrDefaultAsync(m => m.MenuItemId == r.Id, ct)
                ?? throw new RouteRejectedException("Món không tồn tại.");
        }

        item.CategoryId = r.CategoryId;
        item.Name = name;
        item.Price = r.Price;
        item.IsAvailable = r.Available;
        item.Description = description;
        item.ImageUrl = imageUrl;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteItemAsync(int id, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = Db(scope);

        var item = await db.MenuItems.FirstOrDefaultAsync(m => m.MenuItemId == id, ct)
            ?? throw new RouteRejectedException("Món không tồn tại.");

        // Order cũ còn tham chiếu (giữ nguyên lịch sử/doanh thu): không xóa, chỉ cho chuyển sang "hết món"
        if (await db.OrderDetails.AnyAsync(d => d.MenuItemId == id, ct))
            throw new RouteRejectedException("Món đã từng được gọi nên không thể xóa. Hãy đánh dấu 'hết món'.");

        db.Promotions.RemoveRange(await db.Promotions.Where(p => p.MenuItemId == id).ToListAsync(ct));
        db.MenuItems.Remove(item);
        await db.SaveChangesAsync(ct);   // một lần lưu = một transaction
    }

    // ============================ Danh mục ============================
    public async Task SaveCategoryAsync(SaveCategoryRequest r, bool create, CancellationToken ct)
    {
        string name = RequireName(r.Name, "Tên danh mục");

        using var scope = scopes.CreateScope();
        var db = Db(scope);

        int excludeId = create ? 0 : r.Id;
        if (await db.Categories.AnyAsync(c => c.Name == name && c.CategoryId != excludeId, ct))
            throw new RouteRejectedException("Tên danh mục đã tồn tại.");

        if (create)
        {
            db.Categories.Add(new Category { Name = name });
        }
        else
        {
            var cat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryId == r.Id, ct)
                ?? throw new RouteRejectedException("Danh mục không tồn tại.");
            cat.Name = name;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteCategoryAsync(int id, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = Db(scope);

        var cat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryId == id, ct)
            ?? throw new RouteRejectedException("Danh mục không tồn tại.");
        if (await db.MenuItems.AnyAsync(m => m.CategoryId == id, ct))
            throw new RouteRejectedException("Danh mục còn món, hãy xóa hoặc chuyển món sang danh mục khác trước.");

        db.Promotions.RemoveRange(await db.Promotions.Where(p => p.CategoryId == id).ToListAsync(ct));
        db.Categories.Remove(cat);
        await db.SaveChangesAsync(ct);
    }

    // ============================ Khuyến mãi ============================
    public async Task SavePromotionAsync(PromotionDto r, bool create, CancellationToken ct)
    {
        string name = RequireName(r.Name, "Tên khuyến mãi");
        if (r.DiscountPercent is < MenuLimits.MinDiscountPercent or > MenuLimits.MaxDiscountPercent)
            throw new RouteRejectedException(
                $"Mức giảm phải từ {MenuLimits.MinDiscountPercent}% đến {MenuLimits.MaxDiscountPercent}%.");

        DateTime start = AsUtc(r.StartDate), end = AsUtc(r.EndDate);
        if (end < start)
            throw new RouteRejectedException("Ngày kết thúc phải sau ngày bắt đầu.");
        if (r.CategoryId is not null && r.MenuItemId is not null)
            throw new RouteRejectedException("Chỉ chọn một: một món, một danh mục, hoặc để trống (cả thực đơn).");

        using var scope = scopes.CreateScope();
        var db = Db(scope);

        if (r.CategoryId is int cid && !await db.Categories.AnyAsync(c => c.CategoryId == cid, ct))
            throw new RouteRejectedException("Danh mục áp dụng không tồn tại.");
        if (r.MenuItemId is int mid && !await db.MenuItems.AnyAsync(m => m.MenuItemId == mid, ct))
            throw new RouteRejectedException("Món áp dụng không tồn tại.");

        Promotion promo;
        if (create)
        {
            promo = new Promotion();
            db.Promotions.Add(promo);
        }
        else
        {
            promo = await db.Promotions.FirstOrDefaultAsync(p => p.PromotionId == r.Id, ct)
                ?? throw new RouteRejectedException("Khuyến mãi không tồn tại.");
        }

        promo.Name = name;
        promo.DiscountPercent = r.DiscountPercent;
        promo.StartDate = start;
        promo.EndDate = end;
        promo.IsActive = r.IsActive;
        promo.CategoryId = r.CategoryId;
        promo.MenuItemId = r.MenuItemId;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeletePromotionAsync(int id, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = Db(scope);

        var promo = await db.Promotions.FirstOrDefaultAsync(p => p.PromotionId == id, ct)
            ?? throw new RouteRejectedException("Khuyến mãi không tồn tại.");
        db.Promotions.Remove(promo);
        await db.SaveChangesAsync(ct);
    }

    // ============================ helper ============================
    private static RestaurantDbContext Db(IServiceScope scope)
        => scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

    private static string RequireName(string? name, string what)
    {
        string n = name?.Trim() ?? "";
        if (n.Length == 0 || n.Length > MenuLimits.MaxNameLength)
            throw new RouteRejectedException($"{what} phải từ 1 đến {MenuLimits.MaxNameLength} ký tự.");
        return n;
    }

    private static string? Trim(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static DateTime AsUtc(DateTime d) => d.Kind switch
    {
        DateTimeKind.Utc => d,
        DateTimeKind.Local => d.ToUniversalTime(),
        _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
    };

    private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
}