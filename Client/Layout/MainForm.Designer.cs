namespace Client.Layout
{
    partial class MainForm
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
            pnlMain = new Panel();
            lblWelcome = new Label();
            btnSelectTable = new Button();
            btnMenu = new Button();
            btnLoyalty = new Button();
            btnLogout = new Button();
            lblStockAlert = new Label();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.None;
            pnlMain.BackColor = Color.FromArgb(225, 255, 250, 244);
            pnlMain.BorderStyle = BorderStyle.FixedSingle;
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Controls.Add(btnSelectTable);
            pnlMain.Controls.Add(btnMenu);
            pnlMain.Controls.Add(btnLoyalty);
            pnlMain.Controls.Add(btnLogout);
            pnlMain.Location = new Point(259, 48);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(330, 460);
            pnlMain.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = false;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblWelcome.ForeColor = Color.FromArgb(64, 42, 28);
            lblWelcome.Location = new Point(15, 28);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(300, 38);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Xin chào, Quản trị viên";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSelectTable
            // 
            btnSelectTable.BackColor = Color.FromArgb(184, 92, 56);
            btnSelectTable.Cursor = Cursors.Hand;
            btnSelectTable.FlatAppearance.BorderSize = 0;
            btnSelectTable.FlatStyle = FlatStyle.Flat;
            btnSelectTable.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnSelectTable.ForeColor = Color.White;
            btnSelectTable.Location = new Point(50, 92);
            btnSelectTable.Name = "btnSelectTable";
            btnSelectTable.Size = new Size(230, 46);
            btnSelectTable.TabIndex = 1;
            btnSelectTable.Text = "Chọn bàn";
            btnSelectTable.UseVisualStyleBackColor = false;
            btnSelectTable.Click += btnSelectTable_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FromArgb(92, 131, 116);
            btnMenu.Cursor = Cursors.Hand;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(50, 154);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(230, 46);
            btnMenu.TabIndex = 2;
            btnMenu.Text = "Menu";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnLoyalty
            // 
            btnLoyalty.BackColor = Color.FromArgb(217, 155, 67);
            btnLoyalty.Cursor = Cursors.Hand;
            btnLoyalty.FlatAppearance.BorderSize = 0;
            btnLoyalty.FlatStyle = FlatStyle.Flat;
            btnLoyalty.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLoyalty.ForeColor = Color.White;
            btnLoyalty.Location = new Point(50, 216);
            btnLoyalty.Name = "btnLoyalty";
            btnLoyalty.Size = new Size(230, 46);
            btnLoyalty.TabIndex = 3;
            btnLoyalty.Text = "Tích điểm";
            btnLoyalty.UseVisualStyleBackColor = false;
            btnLoyalty.Click += btnLoyalty_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(224, 102, 102);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(50, 380);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(230, 46);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblStockAlert
            // 
            lblStockAlert.AutoSize = true;
            lblStockAlert.BackColor = Color.Transparent;
            lblStockAlert.ForeColor = Color.DarkRed;
            lblStockAlert.Location = new Point(12, 12);
            lblStockAlert.Name = "lblStockAlert";
            lblStockAlert.Size = new Size(0, 20);
            lblStockAlert.TabIndex = 9;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(848, 556);
            Controls.Add(btnSimulation);
            Controls.Add(lblStockAlert);
            Controls.Add(pnlMain);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlMain;
        private Label lblWelcome;
        private Button btnSelectTable;
        private Button btnMenu;
        private Button btnLoyalty;
        private Button btnLogout;
        private Label lblStockAlert;
        private Button btnTable;
        private Button btnOrder;
        private Button btnRegisterAccount;
        private Button btnMenu;
        private Button btnLogout;
        private Button btnSimulation;
    }
}