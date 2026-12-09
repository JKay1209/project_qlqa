namespace Shared.Constants;

// Giới hạn dùng chung cho thực đơn / khuyến mãi. Server kiểm tra lại, Client kiểm tra sớm để báo lỗi nhanh.
public static class MenuLimits
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const int MaxImageUrlLength = 300;
    public const int MaxSearchLength = 100;
    public const decimal MaxPrice = 1_000_000_000m;
    public const int MinDiscountPercent = 1;
    public const int MaxDiscountPercent = 99;
}