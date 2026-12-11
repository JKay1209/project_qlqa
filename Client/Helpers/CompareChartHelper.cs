using Client.LayoutLogics.Simulation;
using ScottPlot.TickGenerators;
using ScottPlot.WinForms;
using System.Globalization;

namespace Client.Helpers;

// Vẽ cột đôi "kỳ gốc / dự kiến" cho từng nhóm chỉ số lên control FormsPlot.
internal static class CompareChartHelper
{
    private const double GroupGap = 3;      // khoảng cách tâm 2 nhóm
    private const double BarOffset = 0.45;  // lệch trái/phải so với tâm nhóm
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public static void Draw(FormsPlot control, CompareChartData data)
    {
        var plot = control.Plot;
        plot.Clear();

        var before = new List<ScottPlot.Bar>();
        var after = new List<ScottPlot.Bar>();
        for (int i = 0; i < data.Groups.Length; i++)
        {
            double center = i * GroupGap;
            before.Add(new ScottPlot.Bar
            {
                Position = center - BarOffset,
                Value = data.Previous[i],
                Size = 0.8,
                FillColor = ScottPlot.Color.FromHex("#6B7280"),
                Label = Short(data.Previous[i])
            });
            after.Add(new ScottPlot.Bar
            {
                Position = center + BarOffset,
                Value = data.Forecast[i],
                Size = 0.8,
                FillColor = ScottPlot.Color.FromHex("#2EC4A6"),
                Label = Short(data.Forecast[i])
            });
        }

        plot.Add.Bars(before).LegendText = "Kỳ gốc";
        plot.Add.Bars(after).LegendText = "Dự kiến";

        // Nhãn trục X: tên nhóm đặt giữa cặp cột
        var ticks = new NumericManual();
        for (int i = 0; i < data.Groups.Length; i++)
            ticks.AddMajor(i * GroupGap, data.Groups[i]);
        plot.Axes.Bottom.TickGenerator = ticks;

        // Trục Y theo triệu đồng
        plot.Axes.Left.TickGenerator = new NumericAutomatic
        {
            LabelFormatter = v => (v / 1_000_000).ToString("0.#", Vi) + " tr"
        };

        if (data.Title.Length > 0) plot.Title(data.Title);
        plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        plot.Axes.Margins(bottom: 0, top: 0.2);   // chừa chỗ cho chữ trên đầu cột
        plot.Axes.AutoScale();
        control.Refresh();
    }

    private static string Short(double v) => (v / 1_000_000).ToString("0.#", Vi);
}