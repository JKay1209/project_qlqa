using System;
using System.Collections.Generic;
using System.Text;
using Shared.Enums;

namespace Shared.DTOs.Inventory
{
    // ---- Nhà cung cấp ----
    public sealed record SupplierDto(int Id, string Name, string? Phone, string? Address);
    public sealed record SaveSupplierRequest(int Id, string Name, string? Phone, string? Address);

    // ---- Nguyên liệu ----
    // Một công thức trạng thái duy nhất cho Server (cảnh báo) và Client (màu, biểu đồ).
    public sealed record IngredientDto(
        int Id, string Name, string Unit, decimal Quantity, decimal MinQuantity,
        int? SupplierId, string? SupplierName)
    {
        public bool IsLow => Quantity <= MinQuantity;
        public bool IsWarning => !IsLow && Quantity <= MinQuantity * 1.5m;
    }

    public sealed record SaveIngredientRequest(
        int Id, string Name, string Unit, decimal MinQuantity, int? SupplierId);

    // ---- Nhập / xuất ----
    // UnitCost và SupplierId chỉ có ý nghĩa khi nhập kho.
    public sealed record InventoryMoveRequest(
        int IngredientId, InventoryMovementType Type, decimal Quantity,
        decimal? UnitCost = null, int? SupplierId = null, string? Note = null);

    // NewQuantity: tồn sau khi ghi. LowAlertSent: lần này vừa chạm mức tối thiểu.
    public sealed record InventoryMoveResult(decimal NewQuantity, bool LowAlertSent);

    // Thời gian là UTC.
    public sealed record InventoryMovementDto(
        int Id, int IngredientId, string IngredientName, string Unit,
        InventoryMovementType Type, decimal Quantity, decimal? UnitCost,
        string? SupplierName, string StaffName, string? Note, DateTime CreatedAt);

    // Server đẩy qua socket (lệnh STOCK_ALERT) khi một nguyên liệu vừa xuống mức tối thiểu.
    public sealed record InventoryAlertEvent(
        int IngredientId, string Name, string Unit, decimal Quantity, decimal MinQuantity);
}
