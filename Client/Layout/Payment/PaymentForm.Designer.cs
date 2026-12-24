namespace Client.Layout.Payment
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            lblTitle = new Label
            {
                Name = "lblTitle",
                AutoSize = true,
                Location = new Point(16, 16),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Text = "Đang tải hóa đơn..."
            };

            lblTotal = new Label
            {
                Name = "lblTotal",
                AutoSize = true,
                Location = new Point(16, 44),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43)
            };

            rbCash = new RadioButton
            {
                Name = "rbCash",
                Text = "Tiền mặt",
                Checked = true,
                Location = new Point(16, 84),
                AutoSize = true
            };

            rbTransfer = new RadioButton
            {
                Name = "rbTransfer",
                Text = "Chuyển khoản (VietQR)",
                Location = new Point(140, 84),
                AutoSize = true
            };

            lblTendered = new Label
            {
                Name = "lblTendered",
                Text = "Khách đưa:",
                AutoSize = true,
                Location = new Point(16, 120)
            };

            nudTendered = new NumericUpDown
            {
                Name = "nudTendered",
                Location = new Point(110, 116),
                Width = 140,
                Maximum = 1_000_000_000m,
                Increment = 10000,
                ThousandsSeparator = true
            };

            lblChange = new Label
            {
                Name = "lblChange",
                AutoSize = true,
                Location = new Point(16, 150),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            picQr = new PictureBox
            {
                Name = "picQr",
                Location = new Point(90, 115),
                Size = new Size(160, 160),
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };

            btnConfirm = new Button
            {
                Name = "btnConfirm",
                Text = "Xác nhận thanh toán",
                Location = new Point(16, 292),
                Width = 170,
                Height = 36
            };

            btnCancel = new Button
            {
                Name = "btnCancel",
                Text = "Hủy",
                Location = new Point(196, 292),
                Width = 80,
                Height = 36
            };

            // ---------- form ----------
            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 350);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaymentForm";
            Text = "Thanh toán";

            Controls.Add(lblTitle);
            Controls.Add(lblTotal);
            Controls.Add(rbCash);
            Controls.Add(rbTransfer);
            Controls.Add(lblTendered);
            Controls.Add(nudTendered);
            Controls.Add(lblChange);
            Controls.Add(picQr);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);

            rbCash.CheckedChanged += RbPaymentMode_CheckedChanged;
            rbTransfer.CheckedChanged += RbPaymentMode_CheckedChanged;
            nudTendered.ValueChanged += NudTendered_ValueChanged;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += BtnCancel_Click;

            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblTitle;
        private Label lblTotal;
        private RadioButton rbCash;
        private RadioButton rbTransfer;
        private Label lblTendered;
        private NumericUpDown nudTendered;
        private Label lblChange;
        private PictureBox picQr;
        private Button btnConfirm;
        private Button btnCancel;
    }
}
