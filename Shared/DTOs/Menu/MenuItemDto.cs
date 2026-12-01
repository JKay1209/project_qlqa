namespace Shared.DTOs.Menu;

// Description / ImageUrl là tùy chọn.
public sealed record MenuItemDto(
    int Id, int CategoryId, string Name, decimal Price, bool Available,
    string? Description = null, string? ImageUrl = null);