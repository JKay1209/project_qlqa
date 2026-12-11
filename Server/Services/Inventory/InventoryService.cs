using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Server.Models.Entities.Inventory;
using Server.Network.Tcp;
using Shared.DTOs.Inventory;
using Shared.Enums;
using Shared.Constants;

namespace Server.Services.Inventory;

// Lỗi nghiệp vụ của kho. Controller đổi Code thành mã HTTP.
public sealed class InventoryException(ErrorCode code, string message) : Exception(message)
{
    public ErrorCode Code { get; } = code;
}

// Kho nguyên liệu: danh sách, nhập/xuất, nhà cung cấp, cảnh báo tồn thấp.
public sealed class InventoryService(
    RestaurantDbContext db,
    TcpSocketServer socket,
    ILogger<InventoryService> logger)
{
    // ============================ Nguyên liệu ============================
    public async Task<List<IngredientDto>> GetIngredientsAsync(bool onlyLow, CancellationToken ct)
    {
        var query = db.Ingredients.AsNoTracking().Where(i => i.IsActive);
        if (onlyLow) query = query.Where(i => i.QuantityOnHand <= i.MinQuantity);

        return await query.OrderBy(i => i.Name)
            .Select(i => new IngredientDto(
                i.IngredientId, i.Name, i.Unit, i.QuantityOnHand, i.MinQuantity,
                i.SupplierId, i.Supplier != null ? i.Supplier.Name : null))
            .ToListAsync(ct);
    }

    public async Task SaveIngredientAsync(SaveIngredientRequest r, bool create, CancellationToken ct)
    {
        string name = RequireText(r.Name, "Tên nguyên liệu", InventoryLimits.MaxNameLength);
        string unit = RequireText(r.Unit, "Đơn vị", InventoryLimits.MaxUnitLength);
        if (r.MinQuantity < 0 || r.MinQuantity > InventoryLimits.MaxQuantity)
            throw Invalid($"Mức tối thiểu phải từ 0 đến {InventoryLimits.MaxQuantity:N0}.");
        await EnsureSupplierAsync(r.SupplierId, ct);

        int excludeId = create ? 0 : r.Id;
        if (await db.Ingredients.AnyAsync(i => i.Name == name && i.IngredientId != excludeId, ct))
            throw new InventoryException(ErrorCode.Conflict, "Tên nguyên liệu đã tồn tại.");

        Ingredient ing;
        if (create)
        {
            ing = new Ingredient();            // tồn đầu = 0, muốn có tồn thì NHẬP KHO để có dòng sổ
            db.Ingredients.Add(ing);
        }
        else
        {
            ing = await db.Ingredients.FirstOrDefaultAsync(i => i.IngredientId == r.Id && i.IsActive, ct)
                ?? throw NotFound("Nguyên liệu không tồn tại.");
        }

        ing.Name = name;
        ing.Unit = unit;
        ing.MinQuantity = r.MinQuantity;
        ing.SupplierId = r.SupplierId;
        await db.SaveChangesAsync(ct);
    }

    // Xóa mềm: giữ nguyên lịch sử nhập/xuất.
    public async Task DeactivateIngredientAsync(int id, CancellationToken ct)
    {
        var ing = await db.Ingredients.FirstOrDefaultAsync(i => i.IngredientId == id && i.IsActive, ct)
            ?? throw NotFound("Nguyên liệu không tồn tại.");
        ing.IsActive = false;
        await db.SaveChangesAsync(ct);
    }

    // ============================ Nhập / xuất ============================
    public async Task<InventoryMoveResult> MoveAsync(int userId, InventoryMoveRequest r, CancellationToken ct)
    {
        if (!Enum.IsDefined(r.Type)) throw Invalid("Loại giao dịch không hợp lệ.");
        if (r.Quantity <= 0 || r.Quantity > InventoryLimits.MaxQuantity)
            throw Invalid($"Số lượng phải lớn hơn 0 và không quá {InventoryLimits.MaxQuantity:N0}.");
        if (r.UnitCost is < 0 or > InventoryLimits.MaxUnitCost) throw Invalid("Đơn giá không hợp lệ.");

        string? note = string.IsNullOrWhiteSpace(r.Note) ? null : r.Note.Trim();
        if (note?.Length > InventoryLimits.MaxNoteLength)
            throw Invalid($"Ghi chú tối đa {InventoryLimits.MaxNoteLength} ký tự.");

        var ing = await db.Ingredients.AsNoTracking()
            .FirstOrDefaultAsync(i => i.IngredientId == r.IngredientId && i.IsActive, ct)
            ?? throw NotFound("Nguyên liệu không tồn tại.");

        // Nhập kho: không chọn nhà cung cấp thì dùng nhà cung cấp mặc định của nguyên liệu
        int? supplierId = r.Type == InventoryMovementType.Import ? r.SupplierId ?? ing.SupplierId : null;
        await EnsureSupplierAsync(supplierId, ct);

        decimal delta = r.Type == InventoryMovementType.Import ? r.Quantity : -r.Quantity;
        decimal after = 0;

        // DB bật EnableRetryOnFailure nên transaction phải chạy trong execution strategy
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();   // chạy lại khi retry thì không dùng dữ liệu cũ
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            // 1 câu UPDATE có điều kiện: hai người xuất cùng lúc thì tồn không bao giờ âm
            int rows = await db.Ingredients
                .Where(i => i.IngredientId == ing.IngredientId && i.QuantityOnHand + delta >= 0)
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.QuantityOnHand, i => i.QuantityOnHand + delta), ct);
            if (rows == 0)
                throw new InventoryException(ErrorCode.Conflict, "Không đủ tồn kho để xuất.");

            db.InventoryMovements.Add(new InventoryMovement
            {
                IngredientId = ing.IngredientId,
                Type = r.Type,
                Quantity = r.Quantity,
                UnitCost = r.Type == InventoryMovementType.Import ? r.UnitCost : null,
                SupplierId = supplierId,
                UserId = userId,
                Note = note
            });
            await db.SaveChangesAsync(ct);

            after = await db.Ingredients.AsNoTracking()
                .Where(i => i.IngredientId == ing.IngredientId)
                .Select(i => i.QuantityOnHand).FirstAsync(ct);
            await tx.CommitAsync(ct);
        });

        // Báo SAU khi đã commit, và chỉ khi vừa chạm mức tối thiểu (không báo lặp mỗi lần xuất)
        decimal before = after - delta;
        bool crossed = r.Type == InventoryMovementType.Export
            && before > ing.MinQuantity && after <= ing.MinQuantity;
        if (crossed)
        {
            socket.PublishInventoryAlert(new InventoryAlertEvent(ing.IngredientId, ing.Name, ing.Unit, after, ing.MinQuantity));
            logger.LogWarning("Nguyên liệu '{Name}' xuống mức thấp: còn {Qty} {Unit}.", ing.Name, after, ing.Unit);
        }

        return new InventoryMoveResult(after, crossed);
    }

    public async Task<List<InventoryMovementDto>> GetMovementsAsync(int? ingredientId, int days, CancellationToken ct)
    {
        days = Math.Clamp(days, 1, 365);
        DateTime from = DateTime.UtcNow.AddDays(-days);

        var list = await db.InventoryMovements.AsNoTracking()
            .Include(m => m.Ingredient).Include(m => m.Supplier).Include(m => m.User)
            .Where(m => m.CreatedAt >= from && (ingredientId == null || m.IngredientId == ingredientId))
            .OrderByDescending(m => m.CreatedAt)
            .Take(500)
            .ToListAsync(ct);

        return list.Select(m => new InventoryMovementDto(
            m.MovementId, m.IngredientId, m.Ingredient.Name, m.Ingredient.Unit, m.Type,
            m.Quantity, m.UnitCost, m.Supplier?.Name, m.User.DisplayName, m.Note,
            DateTime.SpecifyKind(m.CreatedAt, DateTimeKind.Utc))).ToList();   // SQL Server trả Kind = Unspecified
    }

    // ============================ Nhà cung cấp ============================
    public Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct)
        => db.Suppliers.AsNoTracking().Where(s => s.IsActive).OrderBy(s => s.Name)
            .Select(s => new SupplierDto(s.SupplierId, s.Name, s.Phone, s.Address))
            .ToListAsync(ct);

    public async Task SaveSupplierAsync(SaveSupplierRequest r, bool create, CancellationToken ct)
    {
        string name = RequireText(r.Name, "Tên nhà cung cấp", InventoryLimits.MaxNameLength);
        string? phone = string.IsNullOrWhiteSpace(r.Phone) ? null : r.Phone.Trim();
        string? address = string.IsNullOrWhiteSpace(r.Address) ? null : r.Address.Trim();
        if (phone?.Length > InventoryLimits.MaxPhoneLength) throw Invalid("Số điện thoại quá dài.");
        if (address?.Length > InventoryLimits.MaxAddressLength) throw Invalid("Địa chỉ quá dài.");

        int excludeId = create ? 0 : r.Id;
        if (await db.Suppliers.AnyAsync(s => s.Name == name && s.SupplierId != excludeId, ct))
            throw new InventoryException(ErrorCode.Conflict, "Tên nhà cung cấp đã tồn tại.");

        Supplier sup;
        if (create)
        {
            sup = new Supplier();
            db.Suppliers.Add(sup);
        }
        else
        {
            sup = await db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == r.Id && s.IsActive, ct)
                ?? throw NotFound("Nhà cung cấp không tồn tại.");
        }

        sup.Name = name;
        sup.Phone = phone;
        sup.Address = address;
        await db.SaveChangesAsync(ct);
    }

    // ============================ helper ============================
    private async Task EnsureSupplierAsync(int? supplierId, CancellationToken ct)
    {
        if (supplierId is int sid && !await db.Suppliers.AnyAsync(s => s.SupplierId == sid && s.IsActive, ct))
            throw NotFound("Nhà cung cấp không tồn tại.");
    }

    private static string RequireText(string? text, string what, int max)
    {
        string t = text?.Trim() ?? "";
        if (t.Length == 0 || t.Length > max)
            throw Invalid($"{what} phải từ 1 đến {max} ký tự.");
        return t;
    }

    private static InventoryException Invalid(string message) => new(ErrorCode.InvalidRequest, message);
    private static InventoryException NotFound(string message) => new(ErrorCode.NotFound, message);
}