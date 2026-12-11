namespace Shared.Pricing;

// Một công thức giảm giá duy nhất cho Server (tính tiền order) và Client (hiển thị).
public static class Discount
{
    public static decimal Apply(decimal price, int percent)
        => percent <= 0
            ? price
            : decimal.Round(price * (100 - Math.Min(percent, 100)) / 100m, 0, MidpointRounding.AwayFromZero);
}