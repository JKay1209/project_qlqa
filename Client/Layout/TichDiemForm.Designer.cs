namespace Client.Layout
{
    partial class TichDiemForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblEmailKhach = new Label();
            lblDiemHienTai = new Label();
            btnQuayLai = new Button();
            flpQuaDoiDiem = new FlowLayoutPanel();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(64, 42, 28);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblEmailKhach);
            pnlHeader.Controls.Add(lblDiemHienTai);
            pnlHeader.Controls.Add(btnQuayLai);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(606, 66);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.FromArgb(255, 250, 244);
            lblTitle.Location = new Point(21, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(218, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐỔI ĐIỂM TÍCH LŨY";
            // 
            // lblEmailKhach
            // 
            lblEmailKhach.AutoSize = true;
            lblEmailKhach.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblEmailKhach.ForeColor = Color.FromArgb(235, 222, 208);
            lblEmailKhach.Location = new Point(23, 39);
            lblEmailKhach.Name = "lblEmailKhach";
            lblEmailKhach.Size = new Size(150, 19);
            lblEmailKhach.TabIndex = 1;
            lblEmailKhach.Text = "Email: Chưa đăng nhập";
            // 
            // lblDiemHienTai
            // 
            lblDiemHienTai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiemHienTai.BackColor = Color.FromArgb(217, 155, 67);
            lblDiemHienTai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblDiemHienTai.ForeColor = Color.White;
            lblDiemHienTai.Location = new Point(295, 16);
            lblDiemHienTai.Name = "lblDiemHienTai";
            lblDiemHienTai.Size = new Size(179, 33);
            lblDiemHienTai.TabIndex = 2;
            lblDiemHienTai.Text = "Điểm hiện có: 0";
            lblDiemHienTai.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnQuayLai
            // 
            btnQuayLai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuayLai.BackColor = Color.FromArgb(184, 92, 56);
            btnQuayLai.Cursor = Cursors.Hand;
            btnQuayLai.FlatAppearance.BorderSize = 0;
            btnQuayLai.FlatStyle = FlatStyle.Flat;
            btnQuayLai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnQuayLai.ForeColor = Color.White;
            btnQuayLai.Location = new Point(488, 16);
            btnQuayLai.Margin = new Padding(3, 2, 3, 2);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(96, 33);
            btnQuayLai.TabIndex = 3;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = false;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // flpQuaDoiDiem
            // 
            flpQuaDoiDiem.AutoScroll = true;
            flpQuaDoiDiem.BackColor = Color.FromArgb(250, 246, 240);
            flpQuaDoiDiem.Dock = DockStyle.Fill;
            flpQuaDoiDiem.Location = new Point(0, 66);
            flpQuaDoiDiem.Margin = new Padding(3, 2, 3, 2);
            flpQuaDoiDiem.Name = "flpQuaDoiDiem";
            flpQuaDoiDiem.Padding = new Padding(18, 15, 18, 15);
            flpQuaDoiDiem.Size = new Size(606, 447);
            flpQuaDoiDiem.TabIndex = 1;
            flpQuaDoiDiem.Paint += flpQuaDoiDiem_Paint;
            // 
            // TichDiemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(606, 513);
            Controls.Add(flpQuaDoiDiem);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 2, 3, 2);
            Name = "TichDiemForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi điểm tích lũy";
            Load += TichDiemForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblEmailKhach;
        private Label lblDiemHienTai;
        private Button btnQuayLai;
        private FlowLayoutPanel flpQuaDoiDiem;
    }
}