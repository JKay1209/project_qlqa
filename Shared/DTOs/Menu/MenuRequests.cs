namespace Shared.DTOs.Menu;

// MENU_GET: lọc theo danh mục + tìm theo tên món.
public sealed record MenuQueryRequest(int? CategoryId = null, string? Search = null, bool OnlyAvailable = false);

// MENU_ITEM_ADD (Id = 0) / MENU_ITEM_UPDATE (Id = món cần sửa)
public sealed record SaveMenuItemRequest(
    int Id, int CategoryId, string Name, decimal Price, bool Available = true,
    string? Description = null, string? ImageUrl = null);

// MENU_CAT_ADD (Id = 0) / MENU_CAT_UPDATE
public sealed record SaveCategoryRequest(int Id, string Name);

// Dùng cho các lệnh xóa
public sealed record EntityIdRequest(int Id);