namespace Shared.Constants;

// Giới hạn ô nhập mô phỏng. Client kiểm tra sớm và đặt Min/Max cho ô số.
public static class WhatIfLimits
{
    public const decimal MinPricePercent = -50;
    public const decimal MaxPricePercent = 200;
    public const decimal MinDiscountPercent = 0;
    public const decimal MaxDiscountPercent = 90;
    public const decimal MinCostPercent = -50;
    public const decimal MaxCostPercent = 200;
    public const decimal MinCustomerPercent = -90;
    public const decimal MaxCustomerPercent = 300;
    public const decimal MinElasticity = -3;
    public const decimal MaxElasticity = 0;
    public const decimal DefaultElasticity = -0.5m;

    // Server dùng khi kỳ gốc chưa có dòng nhập kho kèm đơn giá: giá vốn = 35% doanh thu.
    public const decimal DefaultCostRatio = 0.35m;
}