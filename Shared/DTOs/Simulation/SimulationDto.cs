using Shared.Enums;

namespace Shared.DTOs.Simulation;

// Dữ liệu thực của kỳ gốc (mặc định: tháng trước, giờ Việt Nam).
// Orders = số order đã thanh toán, dùng làm số lượt khách.
// IngredientCost = tổng chi nhập kho trong kỳ; CostIsEstimated = true nếu là ước tính theo tỷ lệ.
public sealed record SimulationBaselineDto(
    DateOnly From, DateOnly To, int Days,
    decimal Revenue, int Orders, decimal IngredientCost, bool CostIsEstimated);

// Giả định của người dùng, tất cả tính bằng % (5 = tăng 5%). DiscountPercent: 10 = giảm 10%.
public sealed record WhatIfInput(
    decimal PricePercent, decimal DiscountPercent,
    decimal IngredientCostPercent, decimal CustomerPercent, decimal Elasticity);

// Các chỉ số của một kịch bản. Lợi nhuận và biên tính từ 3 số gốc để không bao giờ lệch nhau.
public sealed record WhatIfMetrics(decimal Revenue, decimal Cost, decimal Orders)
{
    public decimal Profit => Revenue - Cost;
    public decimal Margin => Revenue > 0 ? Profit / Revenue : 0;
}

// Kết quả khi CHỈ áp một yếu tố, các yếu tố khác giữ nguyên.
public sealed record FactorEffect(WhatIfFactor Factor, WhatIfMetrics Metrics);