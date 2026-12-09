using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Server.Services.Menu;
using Shared.DTOs.Common;
using Shared.DTOs.Menu;

namespace Server.Controllers;

// API đọc thực đơn. Mọi tài khoản đã đăng nhập đều xem được.
[ApiController]
[Route("api/menu")]
[Authorize]
public class MenuController(MenuService menu, IWebHostEnvironment env) : ControllerBase
{
    private const int MaxSearchLength = 100;
    private static readonly FileExtensionContentTypeProvider Mime = new();
    private static readonly HashSet<string> AllowedExt = [".jpg", ".jpeg", ".png", ".webp"];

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

    // GET /api/menu/{id}/image  — ImageUrl trong DB là TÊN FILE nằm trong App_Data/menu-images
    [HttpGet("{id:int}/image")]
    public async Task<IActionResult> GetImage(int id, CancellationToken ct)
    {
        var item = await menu.GetItemAsync(id, ct);
        if (string.IsNullOrWhiteSpace(item?.ImageUrl)) return NotFound(new ErrorResponse("Món chưa có ảnh."));

        // Chống path traversal: chỉ lấy tên file, kiểm tra đuôi
        string name = Path.GetFileName(item.ImageUrl);
        if (!AllowedExt.Contains(Path.GetExtension(name).ToLowerInvariant()))
            return NotFound(new ErrorResponse("Định dạng ảnh không hỗ trợ."));

        string path = Path.Combine(env.ContentRootPath, "App_Data", "menu-images", name);
        if (!System.IO.File.Exists(path)) return NotFound(new ErrorResponse("Không tìm thấy file ảnh."));

        if (!Mime.TryGetContentType(name, out string? contentType)) contentType = "application/octet-stream";

        Response.Headers.CacheControl = "private, max-age=3600";
        return PhysicalFile(path, contentType,
            lastModified: System.IO.File.GetLastWriteTimeUtc(path),
            entityTag: null,
            enableRangeProcessing: true);   // hỗ trợ tải theo khối / tải tiếp
    }
}