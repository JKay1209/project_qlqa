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

        /// <summary>Kết quả thanh toán khi đóng form bằng OK (null nếu hủy/thất bại).</summary>
        public PaymentResult? Result { get; private set; }

        public PaymentForm(int orderId)
        {
            InitializeComponent();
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

            _total = r.Value!.Total;
            lblTitle.Text = $"Hóa đơn #{_orderId} - {r.Value.TableName}";
            lblTotal.Text = $"Tổng tiền: {MoneyFormat.Vnd(_total)}";
            nudTendered.Value = Math.Min(nudTendered.Maximum, _total);
            UpdateMode();
            btnConfirm.Enabled = true;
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

            if (!cash) _ = LoadQrAsync();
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
            picQr.Image = QRHelper.Create(r.Value!.Payload);
        }

        // ===================== Xác nhận / hủy =====================
        private async void BtnConfirm_Click(object sender, EventArgs e)
        {
            btnConfirm.Enabled = false;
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

                Result = result.Value;
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                if (!IsDisposed) btnConfirm.Enabled = true;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}