using Shared.Enums;

namespace Server.Models.Entities.Inventory;

// Mỗi lần nhập/xuất một dòng. Không sửa, không xóa (sổ kho).
public class InventoryMovement
{
    public int MovementId { get; set; }
    public int IngredientId { get; set; }
    public InventoryMovementType Type { get; set; }
    public decimal Quantity { get; set; }                      // luôn dương, chiều do Type quyết định
    public decimal? UnitCost { get; set; }                     // giá nhập / đơn vị
    public int? SupplierId { get; set; }
    public int UserId { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Ingredient Ingredient { get; set; } = null!;
    public Supplier? Supplier { get; set; }
    public User User { get; set; } = null!;
}