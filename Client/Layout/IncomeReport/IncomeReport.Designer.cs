namespace Client.Layout.IncomeReport
{
    partial class IncomeReportForm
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
            pnlTop = new FlowLayoutPanel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblGroup = new Label();
            cmbGroupBy = new ComboBox();
            btnLoad = new Button();
            btnToday = new Button();
            btnThisMonth = new Button();
            lblSummary = new Label();
            tlpMain = new TableLayoutPanel();
            grpRevenue = new GroupBox();
            dgvRevenue = new DataGridView();
            colRevTime = new DataGridViewTextBoxColumn();
            colRevOrders = new DataGridViewTextBoxColumn();
            colRevRevenue = new DataGridViewTextBoxColumn();
            colRevCash = new DataGridViewTextBoxColumn();
            colRevTransfer = new DataGridViewTextBoxColumn();
            grpBest = new GroupBox();
            dgvBest = new DataGridView();
            colBestRank = new DataGridViewTextBoxColumn();
            colBestName = new DataGridViewTextBoxColumn();
            colBestCategory = new DataGridViewTextBoxColumn();
            colBestQty = new DataGridViewTextBoxColumn();
            colBestRevenue = new DataGridViewTextBoxColumn();
            grpSlow = new GroupBox();
            dgvSlow = new DataGridView();
            colSlowRank = new DataGridViewTextBoxColumn();
            colSlowName = new DataGridViewTextBoxColumn();
            colSlowCategory = new DataGridViewTextBoxColumn();
            colSlowQty = new DataGridViewTextBoxColumn();
            colSlowRevenue = new DataGridViewTextBoxColumn();
            tabMain = new TabControl();
            tabTables = new TabPage();
            tabChart = new TabPage();
            plotRevenue = new ScottPlot.WinForms.FormsPlot();
            pnlTop.SuspendLayout();
            tlpMain.SuspendLayout();
            grpRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            grpBest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBest).BeginInit();
            grpSlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSlow).BeginInit();
            tabMain.SuspendLayout();
            tabTables.SuspendLayout();
            tabChart.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblFrom);
            pnlTop.Controls.Add(dtpFrom);
            pnlTop.Controls.Add(lblTo);
            pnlTop.Controls.Add(dtpTo);
            pnlTop.Controls.Add(lblGroup);
            pnlTop.Controls.Add(cmbGroupBy);
            pnlTop.Controls.Add(btnLoad);
            pnlTop.Controls.Add(btnToday);
            pnlTop.Controls.Add(btnThisMonth);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(9, 11, 9, 5);
            pnlTop.Size = new Size(1257, 64);
            pnlTop.TabIndex = 2;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(12, 20);
            lblFrom.Margin = new Padding(3, 9, 3, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(65, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ ngày:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(83, 15);
            dtpFrom.Margin = new Padding(3, 4, 3, 4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(125, 27);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(225, 20);
            lblTo.Margin = new Padding(14, 9, 3, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(75, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "Đến ngày:";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(306, 15);
            dtpTo.Margin = new Padding(3, 4, 3, 4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(125, 27);
            dtpTo.TabIndex = 3;
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(448, 20);
            lblGroup.Margin = new Padding(14, 9, 3, 0);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(87, 20);
            lblGroup.TabIndex = 4;
            lblGroup.Text = "Nhóm theo:";
            // 
            // cmbGroupBy
            // 
            cmbGroupBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupBy.Location = new Point(541, 15);
            cmbGroupBy.Margin = new Padding(3, 4, 3, 4);
            cmbGroupBy.Name = "cmbGroupBy";
            cmbGroupBy.Size = new Size(125, 28);
            cmbGroupBy.TabIndex = 5;
            // 
            // btnLoad
            // 
            btnLoad.AutoSize = true;
            btnLoad.Location = new Point(687, 15);
            btnLoad.Margin = new Padding(18, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(122, 40);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Xem báo cáo";
            // 
            // btnToday
            // 
            btnToday.AutoSize = true;
            btnToday.Location = new Point(815, 15);
            btnToday.Margin = new Padding(3, 4, 3, 4);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(90, 40);
            btnToday.TabIndex = 7;
            btnToday.Text = "Hôm nay";
            // 
            // btnThisMonth
            // 
            btnThisMonth.AutoSize = true;
            btnThisMonth.Location = new Point(911, 15);
            btnThisMonth.Margin = new Padding(3, 4, 3, 4);
            btnThisMonth.Name = "btnThisMonth";
            btnThisMonth.Size = new Size(99, 40);
            btnThisMonth.TabIndex = 8;
            btnThisMonth.Text = "Tháng này";
            // 
            // lblSummary
            // 
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSummary.Location = new Point(0, 64);
            lblSummary.Name = "lblSummary";
            lblSummary.Padding = new Padding(11, 8, 0, 8);
            lblSummary.Size = new Size(1257, 45);
            lblSummary.TabIndex = 1;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpMain.Controls.Add(grpRevenue, 0, 0);
            tlpMain.Controls.Add(grpBest, 1, 0);
            tlpMain.Controls.Add(grpSlow, 1, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Margin = new Padding(3, 4, 3, 4);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(9, 11, 9, 11);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMain.Size = new Size(1249, 711);
            tlpMain.TabIndex = 0;
            // 
            // grpRevenue
            // 
            grpRevenue.Controls.Add(dgvRevenue);
            grpRevenue.Dock = DockStyle.Fill;
            grpRevenue.Location = new Point(12, 15);
            grpRevenue.Margin = new Padding(3, 4, 3, 4);
            grpRevenue.Name = "grpRevenue";
            grpRevenue.Padding = new Padding(3, 4, 3, 4);
            tlpMain.SetRowSpan(grpRevenue, 2);
            grpRevenue.Size = new Size(547, 681);
            grpRevenue.TabIndex = 0;
            grpRevenue.TabStop = false;
            grpRevenue.Text = "Doanh thu";
            // 
            // dgvRevenue
            // 
            dgvRevenue.ColumnHeadersHeight = 29;
            dgvRevenue.Columns.AddRange(new DataGridViewColumn[] { colRevTime, colRevOrders, colRevRevenue, colRevCash, colRevTransfer });
            dgvRevenue.Location = new Point(0, 0);
            dgvRevenue.Margin = new Padding(3, 4, 3, 4);
            dgvRevenue.Name = "dgvRevenue";
            dgvRevenue.RowHeadersWidth = 51;
            dgvRevenue.Size = new Size(274, 200);
            dgvRevenue.TabIndex = 0;
            // 
            // colRevTime
            // 
            colRevTime.MinimumWidth = 6;
            colRevTime.Name = "colRevTime";
            colRevTime.Width = 125;
            // 
            // colRevOrders
            // 
            colRevOrders.MinimumWidth = 6;
            colRevOrders.Name = "colRevOrders";
            colRevOrders.Width = 125;
            // 
            // colRevRevenue
            // 
            colRevRevenue.MinimumWidth = 6;
            colRevRevenue.Name = "colRevRevenue";
            colRevRevenue.Width = 125;
            // 
            // colRevCash
            // 
            colRevCash.MinimumWidth = 6;
            colRevCash.Name = "colRevCash";
            colRevCash.Width = 125;
            // 
            // colRevTransfer
            // 
            colRevTransfer.MinimumWidth = 6;
            colRevTransfer.Name = "colRevTransfer";
            colRevTransfer.Width = 125;
            // 
            // grpBest
            // 
            grpBest.Controls.Add(dgvBest);
            grpBest.Dock = DockStyle.Fill;
            grpBest.Location = new Point(565, 15);
            grpBest.Margin = new Padding(3, 4, 3, 4);
            grpBest.Name = "grpBest";
            grpBest.Padding = new Padding(3, 4, 3, 4);
            grpBest.Size = new Size(672, 336);
            grpBest.TabIndex = 1;
            grpBest.TabStop = false;
            grpBest.Text = "Món bán chạy";
            // 
            // dgvBest
            // 
            dgvBest.ColumnHeadersHeight = 29;
            dgvBest.Columns.AddRange(new DataGridViewColumn[] { colBestRank, colBestName, colBestCategory, colBestQty, colBestRevenue });
            dgvBest.Location = new Point(0, 0);
            dgvBest.Margin = new Padding(3, 4, 3, 4);
            dgvBest.Name = "dgvBest";
            dgvBest.RowHeadersWidth = 51;
            dgvBest.Size = new Size(274, 200);
            dgvBest.TabIndex = 0;
            // 
            // colBestRank
            // 
            colBestRank.MinimumWidth = 6;
            colBestRank.Name = "colBestRank";
            colBestRank.Width = 125;
            // 
            // colBestName
            // 
            colBestName.MinimumWidth = 6;
            colBestName.Name = "colBestName";
            colBestName.Width = 125;
            // 
            // colBestCategory
            // 
            colBestCategory.MinimumWidth = 6;
            colBestCategory.Name = "colBestCategory";
            colBestCategory.Width = 125;
            // 
            // colBestQty
            // 
            colBestQty.MinimumWidth = 6;
            colBestQty.Name = "colBestQty";
            colBestQty.Width = 125;
            // 
            // colBestRevenue
            // 
            colBestRevenue.MinimumWidth = 6;
            colBestRevenue.Name = "colBestRevenue";
            colBestRevenue.Width = 125;
            // 
            // grpSlow
            // 
            grpSlow.Controls.Add(dgvSlow);
            grpSlow.Dock = DockStyle.Fill;
            grpSlow.Location = new Point(565, 359);
            grpSlow.Margin = new Padding(3, 4, 3, 4);
            grpSlow.Name = "grpSlow";
            grpSlow.Padding = new Padding(3, 4, 3, 4);
            grpSlow.Size = new Size(672, 337);
            grpSlow.TabIndex = 2;
            grpSlow.TabStop = false;
            grpSlow.Text = "Món ế (bán ít nhất)";
            // 
            // dgvSlow
            // 
            dgvSlow.ColumnHeadersHeight = 29;
            dgvSlow.Columns.AddRange(new DataGridViewColumn[] { colSlowRank, colSlowName, colSlowCategory, colSlowQty, colSlowRevenue });
            dgvSlow.Location = new Point(0, 0);
            dgvSlow.Margin = new Padding(3, 4, 3, 4);
            dgvSlow.Name = "dgvSlow";
            dgvSlow.RowHeadersWidth = 51;
            dgvSlow.Size = new Size(274, 200);
            dgvSlow.TabIndex = 0;
            // 
            // colSlowRank
            // 
            colSlowRank.MinimumWidth = 6;
            colSlowRank.Name = "colSlowRank";
            colSlowRank.Width = 125;
            // 
            // colSlowName
            // 
            colSlowName.MinimumWidth = 6;
            colSlowName.Name = "colSlowName";
            colSlowName.Width = 125;
            // 
            // colSlowCategory
            // 
            colSlowCategory.MinimumWidth = 6;
            colSlowCategory.Name = "colSlowCategory";
            colSlowCategory.Width = 125;
            // 
            // colSlowQty
            // 
            colSlowQty.MinimumWidth = 6;
            colSlowQty.Name = "colSlowQty";
            colSlowQty.Width = 125;
            // 
            // colSlowRevenue
            // 
            colSlowRevenue.MinimumWidth = 6;
            colSlowRevenue.Name = "colSlowRevenue";
            colSlowRevenue.Width = 125;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabTables);
            tabMain.Controls.Add(tabChart);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 109);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1257, 744);
            tabMain.TabIndex = 0;
            // 
            // tabTables
            // 
            tabTables.Controls.Add(tlpMain);
            tabTables.Location = new Point(4, 29);
            tabTables.Name = "tabTables";
            tabTables.Size = new Size(1249, 711);
            tabTables.TabIndex = 0;
            tabTables.Text = "Bảng";
            // 
            // tabChart
            // 
            tabChart.Controls.Add(plotRevenue);
            tabChart.Location = new Point(4, 29);
            tabChart.Name = "tabChart";
            tabChart.Size = new Size(1249, 711);
            tabChart.TabIndex = 1;
            tabChart.Text = "Biểu đồ";
            // 
            // plotRevenue
            // 
            plotRevenue.Dock = DockStyle.Fill;
            plotRevenue.Location = new Point(0, 0);
            plotRevenue.Name = "plotRevenue";
            plotRevenue.Size = new Size(1249, 711);
            plotRevenue.TabIndex = 0;
            // 
            // IncomeReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1257, 853);
            Controls.Add(tabMain);
            Controls.Add(lblSummary);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 678);
            Name = "IncomeReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Báo cáo doanh thu";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tlpMain.ResumeLayout(false);
            grpRevenue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            grpBest.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBest).EndInit();
            grpSlow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSlow).EndInit();
            tabMain.ResumeLayout(false);
            tabTables.ResumeLayout(false);
            tabChart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        // Thuộc tính chung của 3 bảng (chỉ giao diện, không liên quan dữ liệu)
        private static void ConfigureGrid(DataGridView g, string name)
        {
            g.Name = name;
            g.Dock = DockStyle.Fill;
            g.AutoGenerateColumns = false;          // cột đã khai báo sẵn ở trên
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = SystemColors.Window;
            g.BorderStyle = BorderStyle.None;
        }
        #endregion

        // ---- control ----
        private FlowLayoutPanel pnlTop;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblGroup;
        private ComboBox cmbGroupBy;
        private Button btnLoad;
        private Button btnToday;
        private Button btnThisMonth;
        private Label lblSummary;
        private TableLayoutPanel tlpMain;
        private GroupBox grpRevenue;
        private GroupBox grpBest;
        private GroupBox grpSlow;
        private DataGridView dgvRevenue;
        private DataGridView dgvBest;
        private DataGridView dgvSlow;
        private TabControl tabMain;
        private TabPage tabTables;
        private TabPage tabChart;
        private ScottPlot.WinForms.FormsPlot plotRevenue;

        // ---- cột ----
        private DataGridViewTextBoxColumn colRevTime;
        private DataGridViewTextBoxColumn colRevOrders;
        private DataGridViewTextBoxColumn colRevRevenue;
        private DataGridViewTextBoxColumn colRevCash;
        private DataGridViewTextBoxColumn colRevTransfer;
        private DataGridViewTextBoxColumn colBestRank;
        private DataGridViewTextBoxColumn colBestName;
        private DataGridViewTextBoxColumn colBestCategory;
        private DataGridViewTextBoxColumn colBestQty;
        private DataGridViewTextBoxColumn colBestRevenue;
        private DataGridViewTextBoxColumn colSlowRank;
        private DataGridViewTextBoxColumn colSlowName;
        private DataGridViewTextBoxColumn colSlowCategory;
        private DataGridViewTextBoxColumn colSlowQty;
        private DataGridViewTextBoxColumn colSlowRevenue;
    }
}