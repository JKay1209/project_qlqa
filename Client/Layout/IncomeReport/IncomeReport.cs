using Client.LayoutLogics.IncomeReport;
using Client.Helpers;
using Shared.Enums;

namespace Client.Layout.IncomeReport
{
    public partial class IncomeReportForm : Form
    {
        private readonly IncomeReportLogic _logic = new();
        private readonly CancellationTokenSource _cts = new();

        public IncomeReportForm()
        {
            InitializeComponent();

            // Nạp lựa chọn cho ComboBox từ Logic
            cmbGroupBy.DataSource = IncomeReportLogic.GroupOptions.ToList();
            cmbGroupBy.DisplayMember = nameof(GroupOption.Text);
            cmbGroupBy.ValueMember = nameof(GroupOption.Value);

            SetRange(IncomeReportLogic.ThisMonth());

            btnLoad.Click += async (_, _) => await LoadAsync();
            btnToday.Click += async (_, _) => { SetRange(IncomeReportLogic.Today()); await LoadAsync(); };
            btnThisMonth.Click += async (_, _) => { SetRange(IncomeReportLogic.ThisMonth()); await LoadAsync(); };
            Shown += async (_, _) => await LoadAsync();   // Shown không chạy ở chế độ Designer
            FormClosing += (_, _) => _cts.Cancel();       // đóng form thì hủy request đang chờ
        }

        // ===================== Đọc / ghi control =====================
        private void SetRange((DateOnly From, DateOnly To) r)
        {
            dtpFrom.Value = r.From.ToDateTime(TimeOnly.MinValue);
            dtpTo.Value = r.To.ToDateTime(TimeOnly.MinValue);
        }

        private async Task LoadAsync()
        {
            var from = DateOnly.FromDateTime(dtpFrom.Value);
            var to = DateOnly.FromDateTime(dtpTo.Value);
            var group = (IncomeReportPeriod)(cmbGroupBy.SelectedValue ?? IncomeReportPeriod.Day);

            SetBusy(true);
            try
            {
                var (ok, data, error) = await _logic.LoadAsync(from, to, group, _cts.Token);
                if (IsDisposed) return;                   // form đã đóng trong lúc chờ

                if (!ok) { MessageBox.Show(error, "Báo cáo"); return; }
                Bind(data!);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }

        private void Bind(ReportScreenData data)
        {
            lblSummary.Text = data.Summary;
            dgvRevenue.DataSource = data.Revenue;
            dgvBest.DataSource = data.BestSellers;
            dgvSlow.DataSource = data.SlowItems;
            ChartHelper.DrawRevenueBars(plotRevenue, data.Chart);
        }

        private void SetBusy(bool busy)
        {
            btnLoad.Enabled = btnToday.Enabled = btnThisMonth.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}