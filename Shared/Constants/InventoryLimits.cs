namespace Shared.Constants
{
    public static class InventoryLimits
    {

    // Giới hạn dùng chung. Server kiểm tra lại, Client kiểm tra sớm để báo lỗi nhanh.
        public const int MaxNameLength = 100;
        public const int MaxUnitLength = 20;
        public const int MaxPhoneLength = 20;
        public const int MaxAddressLength = 200;
        public const int MaxNoteLength = 300;
        public const decimal MaxQuantity = 1_000_000m;
        public const decimal MaxUnitCost = 1_000_000_000m;
    }
}
