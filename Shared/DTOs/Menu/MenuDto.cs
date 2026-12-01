namespace Shared.DTOs.Menu;

// Kết quả GET /api/menu: danh mục + món trong 1 lần gọi (Client không phải gọi 2 lần).
public sealed record MenuDto(List<CategoryDto> Categories, List<MenuItemDto> Items);