using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Server.Models.Entities;

namespace Server.Repositories;

public class MenuRepository(RestaurantDbContext db)
{
    public Task<List<Category>> GetCategoriesAsync(CancellationToken ct = default)
        => db.Categories.AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .ToListAsync(ct);

    public Task<List<MenuItem>> GetItemsAsync(
        int? categoryId, string? search, bool onlyAvailable, CancellationToken ct = default)
    {
        IQueryable<MenuItem> query = db.MenuItems.AsNoTracking();

        if (categoryId is int cid)
            query = query.Where(m => m.CategoryId == cid);

        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = "%" + EscapeLike(search) + "%";
            query = query.Where(m => EF.Functions.Like(m.Name, pattern, "\\"));
        }

        return query.OrderBy(m => m.CategoryId).ThenBy(m => m.Name).ToListAsync(ct);
    }

    public Task<MenuItem?> GetItemAsync(int id, CancellationToken ct = default)
        => db.MenuItems.AsNoTracking().FirstOrDefaultAsync(m => m.MenuItemId == id, ct);

    // Chống SQL injection
    // Người dùng gõ % _ [ thì coi là ký tự thường, không phải ký tự đại diện của LIKE
    private static string EscapeLike(string s)
        => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
}