using Client.LayoutLogics.IncomeReport;
using ScottPlot.TickGenerators;
using ScottPlot.WinForms;

namespace Client.Helpers;

// Vẽ biểu đồ cột doanh thu lên control FormsPlot.
internal static class ChartHelper
{
    private const int MaxLabels = 15;   // quá nhiều nhãn trục X thì chữ đè lên nhau

    public static void DrawRevenueBars(FormsPlot control, ChartData data)
    {
        var plot = control.Plot;
        plot.Clear();

        var bars = plot.Add.Bars(data.Values);
        bars.Color = ScottPlot.Color.FromHex("#2F6FDE");

        // Nhãn trục X: chỉ hiện mỗi "step" cột một nhãn
        int step = (int)Math.Ceiling(data.Labels.Length / (double)MaxLabels);
        var ticks = new NumericManual();
        for (int i = 0; i < data.Labels.Length; i += step)
            ticks.AddMajor(i, data.Labels[i]);
        plot.Axes.Bottom.TickGenerator = ticks;

        // Trục Y hiện dạng 1.500k cho gọn
        plot.Axes.Left.TickGenerator = new NumericAutomatic
        {
            LabelFormatter = v => (v / 1000).ToString("N0") + "k"
        };

        plot.Title(data.Title);
        plot.Axes.Margins(bottom: 0);   // cột bắt đầu sát trục X
        plot.Axes.AutoScale();
        control.Refresh();
    }
}