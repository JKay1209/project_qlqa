using Server.Models.Entities;
using Server.Repositories;
using Shared.DTOs.Menu;

namespace Server.Services.Menu;

// logic: chuẩn hóa tham số, đổi Entity -> DTO.
public class MenuService(MenuRepository repo)
{
    public async Task<MenuDto> GetMenuAsync(
        int? categoryId, string? search, bool onlyAvailable, CancellationToken ct = default)
    {
        string? keyword = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        var categories = await repo.GetCategoriesAsync(ct);
        var items = await repo.GetItemsAsync(categoryId, keyword, onlyAvailable, ct);

        return new MenuDto(
            categories.Select(c => new CategoryDto(c.CategoryId, c.Name)).ToList(),
            items.Select(ToDto).ToList());
    }

    public async Task<MenuItemDto?> GetItemAsync(int id, CancellationToken ct = default)
    {
        var item = await repo.GetItemAsync(id, ct);
        return item is null ? null : ToDto(item);
    }

    private static MenuItemDto ToDto(MenuItem m)
        => new(m.MenuItemId, m.CategoryId, m.Name, m.Price, m.IsAvailable, m.Description, m.ImageUrl);
}