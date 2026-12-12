using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Shared.DTOs.IncomeReport;
using Shared.Enums;

namespace Server.Services.IncomeReport;

// Lỗi nghiệp vụ của báo cáo. Controller đổi Code thành mã HTTP.
public sealed class ReportException(ErrorCode code, string message) : Exception(message)
{
    public ErrorCode Code { get; } = code;
}

// Báo cáo: doanh thu theo ngày/tháng, món bán chạy, món ế.
// DB lưu UTC, báo cáo tính theo giờ Việt Nam (UTC+7).
public sealed class ReportService(RestaurantDbContext db)
{
    private static readonly TimeSpan LocalOffset = TimeSpan.FromHours(7);
    private const int MaxRangeDays = 366;
    private const int MaxTop = 50;

    // ======================= Doanh thu =======================
    public async Task<RevenueReportDto> GetRevenueAsync(
        DateOnly from, DateOnly to, IncomeReportPeriod groupBy, CancellationToken ct)
    {
        var (fromUtc, toUtc) = ToUtcRange(from, to);

        var rows = (await db.Payments.AsNoTracking()
                .Where(p => p.PaidAt >= fromUtc && p.PaidAt < toUtc)
                .Select(p => new { p.OrderId, p.Amount, p.Method, p.PaidAt })
                .ToListAsync(ct))
            .Select(p => new { p.OrderId, p.Amount, p.Method, Local = p.PaidAt + LocalOffset })
            .ToList();

        var grouped = rows
            .GroupBy(r => Bucket(r.Local, groupBy))
            .ToDictionary(g => g.Key, g => new RevenuePointDto(
                g.Key,
                g.Select(x => x.OrderId).Distinct().Count(),
                g.Sum(x => x.Amount),
                g.Where(x => x.Method == PaymentMethod.Cash).Sum(x => x.Amount),
                g.Where(x => x.Method == PaymentMethod.Transfer).Sum(x => x.Amount)));

        // Điền cả ngày/tháng không có doanh thu (= 0) để biểu đồ liên tục
        var points = new List<RevenuePointDto>();
        DateTime end = to.ToDateTime(TimeOnly.MinValue);
        for (DateTime d = Bucket(from.ToDateTime(TimeOnly.MinValue), groupBy);
             d <= end;
             d = groupBy == IncomeReportPeriod.Month ? d.AddMonths(1) : d.AddDays(1))
        {
            points.Add(grouped.TryGetValue(d, out var p) ? p : new RevenuePointDto(d, 0, 0, 0, 0));
        }

        decimal total = rows.Sum(r => r.Amount);
        int orders = rows.Select(r => r.OrderId).Distinct().Count();
        return new RevenueReportDto(from, to, groupBy, total, orders,
            orders > 0 ? Math.Round(total / orders, 0) : 0, points);
    }

    // ======================= Món bán chạy / món ế =======================
    public async Task<ItemSalesReportDto> GetItemSalesAsync(
        DateOnly from, DateOnly to, int top, CancellationToken ct)
    {
        if (top is < 1 or > MaxTop)
            throw new ReportException(ErrorCode.InvalidRequest, $"top phải từ 1 đến {MaxTop}.");

        var (fromUtc, toUtc) = ToUtcRange(from, to);

        // Số lượng + doanh thu theo món, chỉ tính order ĐÃ THANH TOÁN, bỏ món đã hủy
        var sold = await db.OrderDetails.AsNoTracking()
            .Where(d => d.Order.Status == OrderStatus.Paid
                && d.Order.PaidAt >= fromUtc && d.Order.PaidAt < toUtc
                && d.Status != ItemStatus.Cancelled)
            .GroupBy(d => d.MenuItemId)
            .Select(g => new
            {
                MenuItemId = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.UnitPrice * x.Quantity)
            })
            .ToListAsync(ct);

        var menu = await db.MenuItems.AsNoTracking()
            .Select(m => new { m.MenuItemId, m.Name, CategoryName = m.Category.Name, m.IsAvailable })
            .ToListAsync(ct);

        var soldById = sold.ToDictionary(s => s.MenuItemId);
        ItemSalesDto Build(int id, string name, string cat) =>
            soldById.TryGetValue(id, out var s)
                ? new ItemSalesDto(id, name, cat, s.Quantity, s.Revenue)
                : new ItemSalesDto(id, name, cat, 0, 0);

        var best = menu.Where(m => soldById.ContainsKey(m.MenuItemId))
            .Select(m => Build(m.MenuItemId, m.Name, m.CategoryName))
            .OrderByDescending(i => i.Quantity).ThenByDescending(i => i.Revenue).ThenBy(i => i.Name)
            .Take(top).ToList();

        // Món ế: đang kinh doanh, KHÔNG nằm trong top bán chạy, bán ít nhất lên đầu (kể cả 0 phần)
        var bestIds = best.Select(b => b.MenuItemId).ToHashSet();
        var slow = menu.Where(m => m.IsAvailable && !bestIds.Contains(m.MenuItemId))
            .Select(m => Build(m.MenuItemId, m.Name, m.CategoryName))
            .OrderBy(i => i.Quantity).ThenBy(i => i.Name)
            .Take(top).ToList();

        return new ItemSalesReportDto(from, to, best, slow);
    }

    // ======================= helper =======================
    // [from 00:00, to+1 00:00) giờ VN -> UTC
    private static (DateTime FromUtc, DateTime ToUtc) ToUtcRange(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ReportException(ErrorCode.InvalidRequest, "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        if (to.DayNumber - from.DayNumber >= MaxRangeDays)
            throw new ReportException(ErrorCode.InvalidRequest, $"Chỉ xem tối đa {MaxRangeDays} ngày mỗi lần.");

        DateTime fromUtc = DateTime.SpecifyKind(from.ToDateTime(TimeOnly.MinValue) - LocalOffset, DateTimeKind.Utc);
        DateTime toUtc = DateTime.SpecifyKind(to.AddDays(1).ToDateTime(TimeOnly.MinValue) - LocalOffset, DateTimeKind.Utc);
        return (fromUtc, toUtc);
    }

    private static DateTime Bucket(DateTime local, IncomeReportPeriod g)
        => g == IncomeReportPeriod.Month ? new DateTime(local.Year, local.Month, 1) : local.Date;
}