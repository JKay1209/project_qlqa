namespace Server.Models.Entities.Inventory
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;          // kg, lít, quả...
        public decimal QuantityOnHand { get; set; }                // tồn hiện tại
        public decimal MinQuantity { get; set; }                   // dưới mức này là cảnh báo
        public int? SupplierId { get; set; }                       // nhà cung cấp mặc định
        public bool IsActive { get; set; } = true;                 // xóa mềm: giữ lịch sử nhập/xuất

        public Supplier? Supplier { get; set; }
    }
}
