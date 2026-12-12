using Client.Helpers;
using Client.Network.Http;
using Client.Services;
using Shared.DTOs.IncomeReport;
using Shared.Enums;
using System.Net;

namespace Client.LayoutLogics.IncomeReport;

// ===================== Model hiển thị (Layout chỉ bind, không tính toán) =====================
// Tên thuộc tính khớp DataPropertyName của cột trong ReportForm.Designer.cs
internal sealed record RevenueRow(string Time, int Orders, string Revenue, string Cash, string Transfer);
internal sealed record ItemRow(int Rank, string Name, string Category, int Quantity, string Revenue);
internal sealed record ChartData(string Title, string[] Labels, double[] Values);

internal sealed record ReportScreenData(
    string Summary,
    List<RevenueRow> Revenue,
    List<ItemRow> BestSellers,
    List<ItemRow> SlowItems,
    ChartData Chart);

// Một lựa chọn trong ComboBox "Nhóm theo"
internal sealed record GroupOption(string Text, IncomeReportPeriod Value)
{
    public override string ToString() => Text;
}

// Logic màn hình báo cáo: Layout chỉ gọi hàm và hiển thị, không try/catch.
internal sealed class IncomeReportLogic
{
    private const int TopCount = 5;
    private readonly ReportService _service = new();

    // Khớp [Authorize(Roles = "Admin,Manager")] của ReportController
    public static bool CanView(UserRole role) => role is UserRole.Admin or UserRole.Manager;

    public static IReadOnlyList<GroupOption> GroupOptions { get; } =
    [
        new("Theo ngày", IncomeReportPeriod.Day),
        new("Theo tháng", IncomeReportPeriod.Month)
    ];

    // ===================== Khoảng chọn nhanh =====================
    public static (DateOnly From, DateOnly To) Today()
        => (DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today));

    public static (DateOnly From, DateOnly To) ThisMonth()
    {
        var t = DateTime.Today;
        return (new DateOnly(t.Year, t.Month, 1), DateOnly.FromDateTime(t));
    }

    // ===================== Tải toàn bộ dữ liệu màn hình =====================
    // Gọi 2 API song song, gộp thành 1 kết quả để Layout chỉ cần 1 lần gọi.
    public async Task<(bool Ok, ReportScreenData? Data, string? Error)> LoadAsync(
        DateOnly from, DateOnly to, IncomeReportPeriod groupBy, CancellationToken ct = default)
    {
        var revenueTask = RunAsync(() => _service.GetRevenueAsync(from, to, groupBy, ct));
        var itemsTask = RunAsync(() => _service.GetItemsAsync(from, to, TopCount, ct));
        await Task.WhenAll(revenueTask, itemsTask);

        var revenue = revenueTask.Result;
        if (!revenue.Ok) return (false, null, revenue.Error);

        var items = itemsTask.Result;
        if (!items.Ok) return (false, null, items.Error);

        return (true, ToScreenData(revenue.Data!, items.Data!, groupBy), null);
    }

    // ===================== Đổi DTO -> dữ liệu hiển thị =====================
    private static ReportScreenData ToScreenData(RevenueReportDto r, ItemSalesReportDto items, IncomeReportPeriod group)
    {
        string fmt = group == IncomeReportPeriod.Month ? "MM/yyyy" : "dd/MM/yyyy";

        string summary =
            $"Tổng doanh thu: {MoneyFormat.Vnd(r.TotalRevenue)}   |   " +
            $"Số order: {r.TotalOrders}   |   " +
            $"Trung bình/order: {MoneyFormat.Vnd(r.AverageOrderValue)}";

        var revenueRows = r.Points
            .Select(p => new RevenueRow(
                p.Period.ToString(fmt), p.OrderCount,
                MoneyFormat.Number(p.Revenue), MoneyFormat.Number(p.Cash), MoneyFormat.Number(p.Transfer)))
            .ToList();

        string labelFmt = group == IncomeReportPeriod.Month ? "MM/yyyy" : "dd/MM";
        var chart = new ChartData(
            group == IncomeReportPeriod.Month ? "Doanh thu theo tháng (VNĐ)" : "Doanh thu theo ngày (VNĐ)",
            r.Points.Select(p => p.Period.ToString(labelFmt)).ToArray(),
            r.Points.Select(p => (double)p.Revenue).ToArray());

        return new ReportScreenData(summary, revenueRows, ToRows(items.BestSellers), ToRows(items.SlowItems), chart);
    }

    private static List<ItemRow> ToRows(List<ItemSalesDto> items)
        => items.Select((i, idx) => new ItemRow(
                idx + 1, i.Name, i.CategoryName, i.Quantity, MoneyFormat.Number(i.Revenue)))
            .ToList();

    // ===================== Xử lý lỗi chung =====================
    private static async Task<(bool Ok, T? Data, string? Error)> RunAsync<T>(Func<Task<T>> action)
    {
        try { return (true, await action(), null); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        { return (false, default, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        { return (false, default, "Bạn không có quyền xem báo cáo."); }
        catch (ApiException ex) { return (false, default, ex.Message); }
        catch (ApiTimeoutException) { return (false, default, "Hết thời gian chờ server."); }
        catch (ApiConnectionException) { return (false, default, "Không kết nối được tới server. Server đã bật chưa?"); }
        catch (OperationCanceledException) { return (false, default, "Đã hủy."); }
    }
}