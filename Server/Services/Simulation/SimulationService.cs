using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Server.Services.IncomeReport;
using Shared.Constants;
using Shared.DTOs.Simulation;
using Shared.Enums;

namespace Server.Services.Simulation;

// Cấp dữ liệu kỳ gốc cho màn hình what-if. Việc tính toán nằm ở Shared.WhatIfCalculator.
// Doanh thu + số order lấy từ ReportService (đã chuẩn hóa múi giờ VN), giá vốn lấy từ sổ nhập kho.
public sealed class SimulationService(RestaurantDbContext db, ReportService reports)
{
    private static readonly TimeSpan LocalOffset = TimeSpan.FromHours(7);   // cùng quy ước với ReportService

    public async Task<SimulationBaselineDto> GetBaselineAsync(DateOnly? from, DateOnly? to, CancellationToken ct)
    {
        var (f, t) = ResolveRange(from, to);

        // ReportService tự kiểm tra khoảng ngày (ném ReportException nếu sai)
        var revenue = await reports.GetRevenueAsync(f, t, IncomeReportPeriod.Day, ct);

        var (fromUtc, toUtc) = ToUtc(f, t);
        decimal spent = await db.InventoryMovements.AsNoTracking()
            .Where(m => m.Type == InventoryMovementType.Import && m.UnitCost != null
                        && m.CreatedAt >= fromUtc && m.CreatedAt < toUtc)
            .SumAsync(m => m.Quantity * m.UnitCost!.Value, ct);

        bool estimated = spent <= 0;
        decimal cost = estimated
            ? decimal.Round(revenue.TotalRevenue * WhatIfLimits.DefaultCostRatio, 0, MidpointRounding.AwayFromZero)
            : decimal.Round(spent, 0, MidpointRounding.AwayFromZero);

        return new SimulationBaselineDto(
            f, t, t.DayNumber - f.DayNumber + 1,
            revenue.TotalRevenue, revenue.TotalOrders, cost, estimated);
    }

    // Không truyền ngày: lấy cả tháng trước (giờ Việt Nam).
    private static (DateOnly From, DateOnly To) ResolveRange(DateOnly? from, DateOnly? to)
    {
        if (from is null && to is null)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow + LocalOffset);
            var first = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
            return (first, first.AddMonths(1).AddDays(-1));
        }
        if (from is null || to is null)
            throw new ReportException(ErrorCode.InvalidRequest, "Cần nhập cả ngày bắt đầu và ngày kết thúc.");
        return (from.Value, to.Value);
    }

    // [from 00:00, to+1 00:00) giờ VN -> UTC
    private static (DateTime FromUtc, DateTime ToUtc) ToUtc(DateOnly from, DateOnly to)
        => (DateTime.SpecifyKind(from.ToDateTime(TimeOnly.MinValue) - LocalOffset, DateTimeKind.Utc),
            DateTime.SpecifyKind(to.AddDays(1).ToDateTime(TimeOnly.MinValue) - LocalOffset, DateTimeKind.Utc));
}