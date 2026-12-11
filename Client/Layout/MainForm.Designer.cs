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
            lblWelcome = new Label();
            btnSelectTable = new Button();
            btnIncomeReport = new Button();
            btnInventory = new Button();
            lblStockAlert = new Label();
            btnTable = new Button();
            btnOrder = new Button();
            btnLogout = new Button();
            btnRegisterAccount = new Button();
            btnMenu = new Button();
            btnSimulation = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblWelcome.Location = new Point(321, 124);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(276, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Xin chào, Quản trị viên";
            // 
            // btnSelectTable
            // 
            btnSelectTable.Location = new Point(483, 201);
            btnSelectTable.Margin = new Padding(3, 4, 3, 4);
            btnSelectTable.Name = "btnSelectTable";
            btnSelectTable.Size = new Size(81, 31);
            btnSelectTable.TabIndex = 6;
            btnSelectTable.Text = "Chọn bàn";
            btnSelectTable.UseVisualStyleBackColor = true;
            btnSelectTable.Click += btnSelectTable_Click;
            // 
            // btnIncomeReport
            // 
            btnIncomeReport.Location = new Point(235, 392);
            btnIncomeReport.Name = "btnIncomeReport";
            btnIncomeReport.Size = new Size(182, 29);
            btnIncomeReport.TabIndex = 7;
            btnIncomeReport.Text = "Báo cáo doanh thu";
            btnIncomeReport.UseVisualStyleBackColor = true;
            btnIncomeReport.Click += btnIncomeReport_Click;
            // 
            // btnInventory
            // 
            btnInventory.Location = new Point(475, 392);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(94, 29);
            btnInventory.TabIndex = 8;
            btnInventory.Text = "btnInventory";
            btnInventory.UseVisualStyleBackColor = true;
            // 
            // lblStockAlert
            // 
            lblStockAlert.AutoSize = true;
            lblStockAlert.Location = new Point(29, 73);
            lblStockAlert.Name = "lblStockAlert";
            lblStockAlert.Size = new Size(94, 20);
            lblStockAlert.TabIndex = 9;
            lblStockAlert.Text = "lblStockAlert";
            // 
            // btnTable
            // 
            btnTable.Location = new Point(311, 201);
            btnTable.Margin = new Padding(3, 4, 3, 4);
            btnTable.Name = "btnTable";
            btnTable.Size = new Size(121, 31);
            btnTable.TabIndex = 1;
            btnTable.Text = "Quản lý bàn";
            btnTable.UseVisualStyleBackColor = true;
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(311, 328);
            btnOrder.Margin = new Padding(3, 4, 3, 4);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(86, 31);
            btnOrder.TabIndex = 3;
            btnOrder.Text = "Đơn hàng";
            btnOrder.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(483, 328);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(86, 31);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnRegisterAccount
            // 
            btnRegisterAccount.Location = new Point(483, 268);
            btnRegisterAccount.Name = "btnRegisterAccount";
            btnRegisterAccount.Size = new Size(111, 29);
            btnRegisterAccount.TabIndex = 5;
            btnRegisterAccount.Text = "Tạo tài khoản";
            btnRegisterAccount.UseVisualStyleBackColor = true;
            btnRegisterAccount.Click += btnRegisterAccount_Click;
            // 
            // btnMenu
            // 
            btnMenu.Location = new Point(311, 267);
            btnMenu.Margin = new Padding(3, 4, 3, 4);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(86, 31);
            btnMenu.TabIndex = 2;
            btnMenu.Text = "Thực đơn";
            btnMenu.UseVisualStyleBackColor = true;
            // 
            // btnSimulation
            // 
            btnSimulation.Location = new Point(92, 189);
            btnSimulation.Name = "btnSimulation";
            btnSimulation.Size = new Size(94, 29);
            btnSimulation.TabIndex = 10;
            btnSimulation.Text = "Simulation";
            btnSimulation.UseVisualStyleBackColor = true;
            btnSimulation.Click += btnSimulation_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(848, 556);
            Controls.Add(btnSimulation);
            Controls.Add(lblStockAlert);
            Controls.Add(btnInventory);
            Controls.Add(btnIncomeReport);
            Controls.Add(btnSelectTable);
            Controls.Add(btnRegisterAccount);
            Controls.Add(btnLogout);
            Controls.Add(btnOrder);
            Controls.Add(btnMenu);
            Controls.Add(btnTable);
            Controls.Add(lblWelcome);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblWelcome;
        private Button btnSelectTable;
        private Button btnIncomeReport;
        private Button btnInventory;
        private Label lblStockAlert;
        private Button btnTable;
        private Button btnOrder;
        private Button btnRegisterAccount;
        private Button btnMenu;
        private Button btnLogout;
        private Button btnSimulation;
    }
}