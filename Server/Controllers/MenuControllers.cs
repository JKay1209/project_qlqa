using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Services;
using Shared.DTOs.Auth;
using Shared.DTOs.Menu;

namespace Server.Controllers;

// API đọc thực đơn. Mọi tài khoản đã đăng nhập đều xem được.
[ApiController]
[Route("api/menu")]
[Authorize]
public class MenuController(MenuService menu) : ControllerBase
{
    private const int MaxSearchLength = 100;

    // GET /api/menu?categoryId=2&search=cơm&onlyAvailable=true
    [HttpGet]
    public async Task<ActionResult<MenuDto>> GetMenu(
        [FromQuery] int? categoryId,
        [FromQuery] string? search,
        [FromQuery] bool onlyAvailable = false,
        CancellationToken ct = default)
    {
        if (search is { Length: > MaxSearchLength })
            return BadRequest(new ErrorResponse($"Từ khóa tối đa {MaxSearchLength} ký tự."));

        return Ok(await menu.GetMenuAsync(categoryId, search, onlyAvailable, ct));
    }

    // GET /api/menu/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MenuItemDto>> GetItem(int id, CancellationToken ct)
    {
        var item = await menu.GetItemAsync(id, ct);
        return item is null
            ? NotFound(new ErrorResponse("Món không tồn tại."))
            : Ok(item);
    }
}