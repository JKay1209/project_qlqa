using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Services.Inventory;
using Shared.DTOs.Auth;
using Shared.DTOs.Common;
using Shared.DTOs.Inventory;
using Shared.Enums;
using System.Security.Claims;

namespace Server.Controllers;

// API kho nguyên liệu (Task 32).
//   GET    /api/inventory/ingredients[?onlyLow=true]     danh sách nguyên liệu
//   POST   /api/inventory/ingredients                    thêm        (Admin, Manager)
//   PUT    /api/inventory/ingredients/{id}               sửa         (Admin, Manager)
//   DELETE /api/inventory/ingredients/{id}               ẩn          (Admin, Manager)
//   GET    /api/inventory/suppliers   | POST | PUT {id}  nhà cung cấp (ghi: Admin, Manager)
//   GET    /api/inventory/movements?ingredientId=&days=  lịch sử nhập/xuất
//   POST   /api/inventory/movements                      nhập/xuất (Bếp chỉ được xuất)
[ApiController]
[Route("api/inventory")]
[Authorize(Roles = "Admin,Manager,Kitchen")]
public class InventoryController(InventoryService inventory) : ControllerBase
{
    private const string Managers = "Admin,Manager";

    // ---------------- Nguyên liệu ----------------
    [HttpGet("ingredients")]
    public Task<ActionResult<List<IngredientDto>>> GetIngredients(
        [FromQuery] bool onlyLow = false, CancellationToken ct = default)
        => Run(() => inventory.GetIngredientsAsync(onlyLow, ct));

    [HttpPost("ingredients")]
    [Authorize(Roles = Managers)]
    public Task<ActionResult<MessageResponse>> CreateIngredient(
        [FromBody] SaveIngredientRequest request, CancellationToken ct)
        => RunMessage(() => inventory.SaveIngredientAsync(request, create: true, ct), "Đã thêm nguyên liệu.");

    [HttpPut("ingredients/{id:int}")]
    [Authorize(Roles = Managers)]
    public Task<ActionResult<MessageResponse>> UpdateIngredient(
        int id, [FromBody] SaveIngredientRequest request, CancellationToken ct)
        => RunMessage(() => inventory.SaveIngredientAsync(request with { Id = id }, create: false, ct), "Đã lưu nguyên liệu.");

    [HttpDelete("ingredients/{id:int}")]
    [Authorize(Roles = Managers)]
    public Task<ActionResult<MessageResponse>> DeleteIngredient(int id, CancellationToken ct)
        => RunMessage(() => inventory.DeactivateIngredientAsync(id, ct), "Đã ẩn nguyên liệu.");

    // ---------------- Nhà cung cấp ----------------
    [HttpGet("suppliers")]
    public Task<ActionResult<List<SupplierDto>>> GetSuppliers(CancellationToken ct)
        => Run(() => inventory.GetSuppliersAsync(ct));

    [HttpPost("suppliers")]
    [Authorize(Roles = Managers)]
    public Task<ActionResult<MessageResponse>> CreateSupplier(
        [FromBody] SaveSupplierRequest request, CancellationToken ct)
        => RunMessage(() => inventory.SaveSupplierAsync(request, create: true, ct), "Đã thêm nhà cung cấp.");

    [HttpPut("suppliers/{id:int}")]
    [Authorize(Roles = Managers)]
    public Task<ActionResult<MessageResponse>> UpdateSupplier(
        int id, [FromBody] SaveSupplierRequest request, CancellationToken ct)
        => RunMessage(() => inventory.SaveSupplierAsync(request with { Id = id }, create: false, ct), "Đã lưu nhà cung cấp.");

    // ---------------- Nhập / xuất ----------------
    [HttpGet("movements")]
    public Task<ActionResult<List<InventoryMovementDto>>> GetMovements(
        [FromQuery] int? ingredientId, [FromQuery] int days = 30, CancellationToken ct = default)
        => Run(() => inventory.GetMovementsAsync(ingredientId, days, ct));

    [HttpPost("movements")]
    public Task<ActionResult<InventoryMoveResult>> Move([FromBody] InventoryMoveRequest request, CancellationToken ct)
    {
        // Bếp chỉ được xuất. Server kiểm tra, không tin Client ẩn nút.
        if (request.Type == InventoryMovementType.Import && User.IsInRole("Kitchen"))
            return Task.FromResult<ActionResult<InventoryMoveResult>>(Forbid());

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            return Task.FromResult<ActionResult<InventoryMoveResult>>(Unauthorized());

        return Run(() => inventory.MoveAsync(userId, request, ct));
    }

    // ---------------- helper ----------------
    private Task<ActionResult<MessageResponse>> RunMessage(Func<Task> action, string okMessage)
        => Run(async () =>
        {
            await action();
            return new MessageResponse(okMessage);
        });

    // InventoryException -> mã HTTP + {"message": "..."}
    private async Task<ActionResult<T>> Run<T>(Func<Task<T>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (InventoryException ex)
        {
            var body = new ErrorResponse(ex.Message);
            return ex.Code switch
            {
                ErrorCode.NotFound => NotFound(body),
                ErrorCode.Conflict => Conflict(body),
                _ => BadRequest(body)
            };
        }
    }
}