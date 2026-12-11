using Client.LayoutLogics.Inventory;
using ScottPlot.TickGenerators;
using ScottPlot.WinForms;

namespace Client.Helpers;

// Vẽ biểu đồ cột ngang "tồn kho so với mức tối thiểu" lên control FormsPlot.
// Mỗi nguyên liệu một thanh, màu theo mức, vạch đứt đỏ ở 100% = mức tối thiểu.
internal static class InventoryChartHelper
{
    public static void Draw(FormsPlot control, InventoryChartData data)
    {
        var plot = control.Plot;
        plot.Clear();

        int n = data.Labels.Length;
        if (n == 0) { control.Refresh(); return; }

        // Thiếu nhiều nhất nằm trên cùng: Position lớn = nằm cao
        var bars = new List<ScottPlot.Bar>();
        for (int i = 0; i < n; i++)
            bars.Add(new ScottPlot.Bar
            {
                Position = n - 1 - i,
                Value = data.Percents[i],
                FillColor = ColorOf(data.Levels[i]),
                Size = 0.6
            });

        var barPlot = plot.Add.Bars(bars);
        barPlot.Horizontal = true;

        // Nhãn trục trái: tên + "tồn/tối thiểu đơn vị"
        var ticks = new NumericManual();
        for (int i = 0; i < n; i++)
            ticks.AddMajor(n - 1 - i, data.Labels[i]);
        plot.Axes.Left.TickGenerator = ticks;

        // Vạch mức tối thiểu
        var min = plot.Add.VerticalLine(100);
        min.Color = ScottPlot.Color.FromHex("#C0392B");
        min.LineWidth = 2;
        min.LinePattern = ScottPlot.LinePattern.Dashed;

        plot.Axes.Bottom.TickGenerator = new NumericAutomatic
        {
            LabelFormatter = v => v.ToString("0") + "%"
        };

        plot.Title(data.Title);
        plot.Axes.SetLimits(left: 0, right: 320, bottom: -0.7, top: n - 0.3);
        control.Refresh();
    }

    private static ScottPlot.Color ColorOf(InventoryLevel level) => level switch
    {
        InventoryLevel.Low => ScottPlot.Color.FromHex("#D9534F"),       // đỏ: cần nhập
        InventoryLevel.Warning => ScottPlot.Color.FromHex("#F0AD4E"),   // vàng: sắp hết
        _ => ScottPlot.Color.FromHex("#4CAF50")                     // xanh: đủ
    };
}