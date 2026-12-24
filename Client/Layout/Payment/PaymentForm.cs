using Client.LayoutLogics.Payment;
using Client.Helpers;
using Shared.DTOs.Payment;

namespace Client.Layout.Payment
{
    // Form thanh toán: xem hóa đơn, chọn tiền mặt/chuyển khoản, xác nhận.
    // Giao diện khai báo ở PaymentForm.Designer.cs theo đúng khuôn mẫu các form khác trong project.
    public partial class PaymentForm : Form
    {
        private readonly PaymentLogic _logic = new();
        private readonly int _orderId;
        private decimal _total;
        private readonly TextBox _phone = new() { PlaceholderText = "SĐT khách tích điểm (tùy chọn)", MaxLength = 12 };
        private readonly ListBox _lines = new() { HorizontalScrollbar = true };
        private bool _paying, _loaded, _qrReady;

        /// <summary>Kết quả thanh toán khi đóng form bằng OK (null nếu hủy/thất bại).</summary>
        public PaymentResult? Result { get; private set; }

        public PaymentForm(int orderId)
        {
            InitializeComponent();
            int width = ClientSize.Width;
            ClientSize = new Size(width + 325, ClientSize.Height);
            _lines.SetBounds(width, 15, 310, ClientSize.Height - 74);
            _phone.SetBounds(width, ClientSize.Height - 46, 310, 28);
            Controls.AddRange([_lines, _phone]);
            FormClosing += (_, e) => e.Cancel = _paying;
            btnConfirm.Enabled = false;
            rbCash.Enabled = rbTransfer.Enabled = false;
            _orderId = orderId;
            Shown += async (_, _) => await LoadInvoiceAsync();
        }

        // ===================== Tải hóa đơn =====================
        private async Task LoadInvoiceAsync()
        {
            btnConfirm.Enabled = false;
            var r = await _logic.GetInvoiceAsync(_orderId);
            if (IsDisposed) return;

            if (!r.Ok)
            {
                MessageBox.Show(r.Error, "Không tải được hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            foreach (var line in r.Value!.Lines)
                _lines.Items.Add($"{line.Quantity} × {line.Name}   {MoneyFormat.Vnd(line.LineTotal)} {line.Note}");
            _total = r.Value.Total;
            _logic.ExpectedTotal = _total;
            _loaded = true;
            rbCash.Enabled = rbTransfer.Enabled = true;
            lblTitle.Text = $"Hóa đơn #{_orderId} - {r.Value.TableName}";
            lblTotal.Text = $"Tổng tiền: {MoneyFormat.Vnd(_total)}";
            nudTendered.Value = Math.Min(nudTendered.Maximum, _total);
            UpdateMode();
        }

        // ===================== Đổi phương thức =====================
        private void RbPaymentMode_CheckedChanged(object sender, EventArgs e) => UpdateMode();

        private void UpdateMode()
        {
            bool cash = rbCash.Checked;
            nudTendered.Visible = cash;
            lblChange.Visible = cash;
            picQr.Visible = !cash;
            UpdateChange();

            btnConfirm.Enabled = _loaded && cash && !_paying;
            _qrReady = false;
            if (!cash && rbTransfer.Checked && _loaded) _ = LoadQrAsync();
        }

        private void NudTendered_ValueChanged(object sender, EventArgs e) => UpdateChange();

        private void UpdateChange()
        {
            if (!rbCash.Checked) return;
            var calc = PaymentLogic.CalculateCash(_total, nudTendered.Value);
            lblChange.Text = calc.Enough
                ? $"Tiền thối: {MoneyFormat.Vnd(calc.Change)}"
                : $"Còn thiếu: {MoneyFormat.Vnd(calc.Shortfall)}";
            lblChange.ForeColor = calc.Enough ? Color.SeaGreen : Color.Red;
        }

        private async Task LoadQrAsync()
        {
            var r = await _logic.GetVietQrAsync(_orderId);
            if (IsDisposed) return;

            if (!r.Ok)
            {
                MessageBox.Show(r.Error, "Không lấy được mã VietQR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rbCash.Checked = true;
                return;
            }
            if (!rbTransfer.Checked) return;
            if (r.Value!.Amount != _total)
            {
                MessageBox.Show("Hóa đơn đã thay đổi. Hãy mở lại để kiểm tra.");
                Close();
                return;
            }
            picQr.Image?.Dispose();
            picQr.Image = QRHelper.Create(r.Value.Payload);
            _qrReady = true;
            btnConfirm.Enabled = !_paying;
        }

        // ===================== Xác nhận / hủy =====================
        private async void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (_paying || !_loaded || (!rbCash.Checked && !_qrReady)) return;
            if (rbTransfer.Checked && MessageBox.Show($"Đã nhận đủ {MoneyFormat.Vnd(_total)} trong tài khoản?",
                "Xác nhận chuyển khoản", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            _logic.CustomerPhone = _phone.Text.Trim();
            _paying = true;
            btnCancel.Enabled = rbCash.Enabled = rbTransfer.Enabled = btnConfirm.Enabled = false;
            try
            {
                var result = rbCash.Checked
                    ? await _logic.PayCashAsync(_orderId, nudTendered.Value)
                    : await _logic.ConfirmTransferAsync(_orderId, _total);

                if (IsDisposed) return;

                if (!result.Ok)
                {
                    MessageBox.Show(result.Error, "Thanh toán thất bại",
                        MessageBoxButtons.OK, result.Uncertain ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
                    return;
                }

                _paying = false;
                Result = result.Value;
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                _paying = false;
                if (!IsDisposed) btnCancel.Enabled = rbCash.Enabled = rbTransfer.Enabled = btnConfirm.Enabled = true;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
