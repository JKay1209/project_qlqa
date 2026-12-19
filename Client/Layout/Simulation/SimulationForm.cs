using Client.Helpers;
using Client.LayoutLogics.Simulation;

namespace Client.Layout.Simulation
{
    public partial class SimulationForm : Form
    {
        private readonly SimulationLogic _logic = new();
        private readonly CancellationTokenSource _cts = new();
        private readonly GroupBox[] _factorBoxes;                              // thứ tự = enum WhatIfFactor
        private readonly ScottPlot.WinForms.FormsPlot[] _factorPlots;

        public SimulationForm()
        {
            InitializeComponent();
            _factorBoxes = [grpPrice, grpDiscount, grpCost, grpCustomers];
            _factorPlots = [plotPrice, plotDiscount, plotCost, plotCustomers];

            var (from, to) = SimulationLogic.PreviousMonth();                  // mặc định: tháng trước
            dtpFrom.Value = from.ToDateTime(TimeOnly.MinValue);
            dtpTo.Value = to.ToDateTime(TimeOnly.MinValue);

            btnLoad.Click += async (_, _) => await LoadBaselineAsync();
            btnCalc.Click += (_, _) => Calculate();
            Shown += async (_, _) => await LoadBaselineAsync();                // Shown không chạy ở chế độ Designer
            FormClosing += (_, _) => _cts.Cancel();                            // đóng form thì hủy request đang chờ
        }

        // ===================== Tải kỳ gốc =====================
        private async Task LoadBaselineAsync()
        {
            var from = DateOnly.FromDateTime(dtpFrom.Value);
            var to = DateOnly.FromDateTime(dtpTo.Value);

            SetBusy(true);
            try
            {
                var (ok, text, error) = await _logic.LoadBaselineAsync(from, to, _cts.Token);
                if (IsDisposed) return;                       // form đã đóng trong lúc chờ
                if (!ok) { MessageBox.Show(error, "Mô phỏng"); return; }
                lblBaseline.Text = text;
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
            Calculate();                                      // có kỳ gốc là vẽ ngay với giả định hiện tại
        }

        // ===================== Tính và hiển thị =====================
        private void Calculate()
        {
            var (ok, data, error) = _logic.Calculate(
                Value(chkPrice, nudPrice), Value(chkDiscount, nudDiscount),
                Value(chkCost, nudCost), Value(chkCustomers, nudCustomers), nudElasticity.Value);
            if (!ok) { MessageBox.Show(error, "Mô phỏng"); return; }
            Bind(data!);
        }

        // Checkbox chưa tick = yếu tố không áp dụng (null)
        private static decimal? Value(CheckBox check, NumericUpDown box) => check.Checked ? box.Value : null;

        private void Bind(SimulationScreenData data)
        {
            lblSummary.Text = data.Summary;
            dgvMetrics.DataSource = data.Metrics;
            CompareChartHelper.Draw(plotMain, data.MainChart);

            for (int i = 0; i < _factorPlots.Length; i++)
            {
                _factorBoxes[i].Text = data.Factors[i].Title;
                CompareChartHelper.Draw(_factorPlots[i], data.Factors[i].Chart);
            }
        }

        private void SetBusy(bool busy)
        {
            btnLoad.Enabled = btnCalc.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}