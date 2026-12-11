using Shared.Enums;

namespace Shared.DTOs.IncomeReport;


// Một cột trên biểu đồ/bảng doanh thu. Period = ngày (hoặc ngày 1 của tháng), giờ Việt Nam.
public sealed record RevenuePointDto(
    DateTime Period, int OrderCount, decimal Revenue, decimal Cash, decimal Transfer);

public sealed record RevenueReportDto(
    DateOnly From, DateOnly To, IncomeReportPeriod GroupBy,
    decimal TotalRevenue, int TotalOrders, decimal AverageOrderValue,
    List<RevenuePointDto> Points);

public sealed record ItemSalesDto(
    int MenuItemId, string Name, string CategoryName, int Quantity, decimal Revenue);

public sealed record ItemSalesReportDto(
    DateOnly From, DateOnly To,
    List<ItemSalesDto> BestSellers,   // bán nhiều nhất
    List<ItemSalesDto> SlowItems);    // bán ít / không bán được
