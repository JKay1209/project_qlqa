using Client.Helpers;
using Client.Network.Http;
using Client.Services;
using Shared.Constants;
using Shared.DTOs.Simulation;
using Shared.Enums;
using Shared.Pricing;
using System.Globalization;
using System.Net;

namespace Client.LayoutLogics.Simulation;

// ===================== Model hiển thị (Layout chỉ bind, không tính toán) =====================
// Tên thuộc tính khớp DataPropertyName của cột trong SimulationForm.Designer.cs
internal sealed record MetricRow(string Name, string Previous, string Forecast, string Delta);

// Dữ liệu thuần cho biểu đồ cột đôi: Helper quyết định cách vẽ
internal sealed record CompareChartData(string Title, string[] Groups, double[] Previous, double[] Forecast);

internal sealed record FactorPanel(string Title, CompareChartData Chart);

internal sealed record SimulationScreenData(
    string Summary,
    List<MetricRow> Metrics,
    CompareChartData MainChart,
    List<FactorPanel> Factors);          // đúng 4 phần tử, thứ tự = enum WhatIfFactor

// Logic màn hình what-if: Layout chỉ gọi hàm và hiển thị, không try/catch.
internal sealed class SimulationLogic
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly string[] FactorNames = ["Giá bán", "Discount", "Chi phí nguyên liệu", "Số lượng khách"];

    private readonly SimulationService _service = new();
    private SimulationBaselineDto? _baseline;

    // Khớp [Authorize(Roles = "Admin,Manager")] của SimulationController
    public static bool CanView(UserRole role) => role is UserRole.Admin or UserRole.Manager;

    public static (DateOnly From, DateOnly To) PreviousMonth()
    {
        var t = DateTime.Today;
        var first = new DateOnly(t.Year, t.Month, 1).AddMonths(-1);
        return (first, first.AddMonths(1).AddDays(-1));
    }

    // ===================== Tải kỳ gốc =====================
    public async Task<(bool Ok, string? Text, string? Error)> LoadBaselineAsync(
        DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        if (to < from) return (false, null, "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");

        var r = await RunAsync(() => _service.GetBaselineAsync(from, to, ct));
        if (!r.Ok) return (false, null, r.Error);

        _baseline = r.Data;
        return (true, BaselineText(r.Data!), null);
    }

    // ===================== Tính mô phỏng (thuần tính toán, không gọi mạng) =====================
    // Mỗi giá trị null = checkbox chưa tick = không áp dụng yếu tố đó.
    public (bool Ok, SimulationScreenData? Data, string? Error) Calculate(
        decimal? price, decimal? discount, decimal? ingredientCost, decimal? customers, decimal elasticity)
    {
        if (_baseline is not { } b) return (false, null, "Chưa tải dữ liệu kỳ gốc.");
        if (b.Revenue <= 0) return (false, null, "Kỳ gốc chưa có doanh thu nên không có cơ sở để mô phỏng. Hãy chọn kỳ khác.");

        string? error =
            OutOfRange(price, WhatIfLimits.MinPricePercent, WhatIfLimits.MaxPricePercent, "Giá bán")
            ?? OutOfRange(discount, WhatIfLimits.MinDiscountPercent, WhatIfLimits.MaxDiscountPercent, "Discount")
            ?? OutOfRange(ingredientCost, WhatIfLimits.MinCostPercent, WhatIfLimits.MaxCostPercent, "Chi phí nguyên liệu")
            ?? OutOfRange(customers, WhatIfLimits.MinCustomerPercent, WhatIfLimits.MaxCustomerPercent, "Số lượng khách")
            ?? OutOfRange(elasticity, WhatIfLimits.MinElasticity, WhatIfLimits.MaxElasticity, "Độ co giãn");
        if (error is not null) return (false, null, error);

        var input = new WhatIfInput(price ?? 0, discount ?? 0, ingredientCost ?? 0, customers ?? 0, elasticity);
        var before = WhatifCalculator.Baseline(b);
        var after = WhatifCalculator.Apply(b, input);
        var effects = WhatifCalculator.ByFactor(b, input);

        decimal?[] values = [price, discount, ingredientCost, customers];
        var panels = effects.Select((e, i) => new FactorPanel(
            FactorTitle(FactorNames[i], values[i], e.Factor == WhatIfFactor.Discount, before, e.Metrics),
            Chart("", ["Doanh thu", "Lợi nhuận gộp"],
                [before.Revenue, before.Profit], [e.Metrics.Revenue, e.Metrics.Profit]))).ToList();

        var data = new SimulationScreenData(
            $"Dự kiến so với kỳ gốc: doanh thu {Pct(before.Revenue, after.Revenue)}, lợi nhuận gộp {Pct(before.Profit, after.Profit)}.",
            ToRows(before, after),
            Chart("Kỳ gốc và dự kiến (triệu đồng)", ["Doanh thu", "Giá vốn", "Lợi nhuận gộp"],
                [before.Revenue, before.Cost, before.Profit], [after.Revenue, after.Cost, after.Profit]),
            panels);
        return (true, data, null);
    }

    // ===================== Đổi số -> dữ liệu hiển thị =====================
    private static List<MetricRow> ToRows(WhatIfMetrics b, WhatIfMetrics a) =>
    [
        new("Doanh thu", MoneyFormat.Million(b.Revenue), MoneyFormat.Million(a.Revenue), DeltaMoney(b.Revenue, a.Revenue)),
        new("Giá vốn nguyên liệu", MoneyFormat.Million(b.Cost), MoneyFormat.Million(a.Cost), DeltaMoney(b.Cost, a.Cost)),
        new("Lợi nhuận gộp", MoneyFormat.Million(b.Profit), MoneyFormat.Million(a.Profit), DeltaMoney(b.Profit, a.Profit)),
        new("Biên lợi nhuận", Percent(b.Margin), Percent(a.Margin), Signed((a.Margin - b.Margin) * 100m, "N1", " điểm %")),
        new("Số order (lượt khách)", b.Orders.ToString("N0", Vi), a.Orders.ToString("N0", Vi),
            $"{Signed(a.Orders - b.Orders, "N0")} ({Pct(b.Orders, a.Orders)})")
    ];

    private static CompareChartData Chart(string title, string[] groups, decimal[] before, decimal[] after)
        => new(title, groups, before.Select(v => (double)v).ToArray(), after.Select(v => (double)v).ToArray());

    private static string FactorTitle(string name, decimal? value, bool isDiscount, WhatIfMetrics b, WhatIfMetrics m)
    {
        if (value is null) return $"{name}: không áp dụng";
        string v = isDiscount ? $"giảm {value.Value.ToString("0.#", Vi)}%" : Signed(value.Value, "0.#", "%");
        return $"{name} {v}: doanh thu {Pct(b.Revenue, m.Revenue)}, lợi nhuận {Pct(b.Profit, m.Profit)}";
    }

    private static string BaselineText(SimulationBaselineDto b)
    {
        string cost = b.CostIsEstimated
            ? $"giá vốn {MoneyFormat.Million(b.IngredientCost)} (ƯỚC TÍNH {WhatIfLimits.DefaultCostRatio:P0} doanh thu vì kỳ này chưa có dòng nhập kho kèm đơn giá)"
            : $"giá vốn {MoneyFormat.Million(b.IngredientCost)} (tổng chi nhập kho)";
        return $"Kỳ gốc {b.From:dd/MM/yyyy} - {b.To:dd/MM/yyyy} ({b.Days} ngày): " +
               $"doanh thu {MoneyFormat.Million(b.Revenue)}, {b.Orders} order, {cost}.";
    }

    // ===================== Định dạng =====================
    private static string Signed(decimal v, string format, string suffix = "")
        => (v > 0 ? "+" : "") + v.ToString(format, Vi) + suffix;

    private static string Pct(decimal before, decimal after)
        => before == 0 ? "-" : Signed((after - before) / before * 100m, "N1", "%");

    private static string DeltaMoney(decimal before, decimal after)
        => $"{Signed((after - before) / 1_000_000m, "N1", " tr")} ({Pct(before, after)})";

    private static string Percent(decimal ratio) => (ratio * 100m).ToString("N1", Vi) + "%";

    private static string? OutOfRange(decimal? v, decimal min, decimal max, string what)
        => v is { } x && (x < min || x > max) ? $"{what} phải từ {min:0.#} đến {max:0.#}." : null;

    // ===================== Xử lý lỗi chung =====================
    private static async Task<(bool Ok, T? Data, string? Error)> RunAsync<T>(Func<Task<T>> action)
    {
        try { return (true, await action(), null); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        { return (false, default, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        { return (false, default, "Bạn không có quyền dùng chức năng mô phỏng."); }
        catch (ApiException ex) { return (false, default, ex.Message); }
        catch (ApiTimeoutException) { return (false, default, "Hết thời gian chờ server."); }
        catch (ApiConnectionException) { return (false, default, "Không kết nối được tới server. Server đã bật chưa?"); }
        catch (OperationCanceledException) { return (false, default, "Đã hủy."); }
    }
}