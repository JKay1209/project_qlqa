using Shared.DTOs.Simulation;
using Shared.Enums;

namespace Shared.Pricing;

// Công thức mô phỏng duy nhất. Hàm thuần: không gọi mạng, không đọc DB.
public static class WhatifCalculator
{
    public static WhatIfMetrics Baseline(SimulationBaselineDto b)
        => new(b.Revenue, b.IngredientCost, b.Orders);

    // Áp TẤT CẢ giả định cùng lúc.
    public static WhatIfMetrics Apply(SimulationBaselineDto b, WhatIfInput i)
    {
        decimal netPrice = (1 + i.PricePercent / 100m) * (1 - i.DiscountPercent / 100m);   // giá ròng so với gốc
        decimal fromPrice = Math.Max(0m, 1 + i.Elasticity * (netPrice - 1));                // khách phản ứng với giá
        decimal fromCustomers = Math.Max(0m, 1 + i.CustomerPercent / 100m);                 // giả định số khách
        decimal volume = fromPrice * fromCustomers;
        decimal costFactor = Math.Max(0m, 1 + i.IngredientCostPercent / 100m);

        return new WhatIfMetrics(
            Round(b.Revenue * netPrice * volume),
            Round(b.IngredientCost * costFactor * volume),   // nguyên liệu dùng theo lượng bán, không theo giá bán
            Round(b.Orders * volume));
    }

    // Áp TỪNG yếu tố riêng, cùng độ co giãn. Thứ tự trả về đúng thứ tự enum WhatIfFactor.
    public static List<FactorEffect> ByFactor(SimulationBaselineDto b, WhatIfInput i)
    {
        var zero = i with { PricePercent = 0, DiscountPercent = 0, IngredientCostPercent = 0, CustomerPercent = 0 };
        return
        [
            new(WhatIfFactor.Price,          Apply(b, zero with { PricePercent = i.PricePercent })),
            new(WhatIfFactor.Discount,       Apply(b, zero with { DiscountPercent = i.DiscountPercent })),
            new(WhatIfFactor.IngredientCost, Apply(b, zero with { IngredientCostPercent = i.IngredientCostPercent })),
            new(WhatIfFactor.Customers,      Apply(b, zero with { CustomerPercent = i.CustomerPercent }))
        ];
    }

    private static decimal Round(decimal v) => decimal.Round(v, 0, MidpointRounding.AwayFromZero);
}