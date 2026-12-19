using Shared.Constants;

namespace Client.Layout.Simulation
{
    partial class SimulationForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            // ---------- tiêu đề + kỳ gốc ----------
            lblTitle = new Label
            {
                Name = "lblTitle",
                Dock = DockStyle.Top,
                Height = 40,
                UseMnemonic = false,
                Text = "MÔ PHỎNG DOANH THU & LỢI NHUẬN",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Padding = new Padding(10, 8, 0, 0)
            };
            lblSubtitle = new Label
            {
                Name = "lblSubtitle",
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = Color.DimGray,
                Padding = new Padding(10, 0, 0, 0),
                Text = "Kết quả dựa trên giả định do chủ quán nhập, không phải dự báo chắc chắn"
            };
            dtpFrom = new DateTimePicker { Name = "dtpFrom", Format = DateTimePickerFormat.Short, Width = 110 };
            dtpTo = new DateTimePicker { Name = "dtpTo", Format = DateTimePickerFormat.Short, Width = 110 };
            btnLoad = new Button { Name = "btnLoad", Text = "Tải kỳ gốc", AutoSize = true };
            pnlPeriod = new FlowLayoutPanel { Name = "pnlPeriod", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 4, 8, 4) };
            pnlPeriod.Controls.AddRange(new Control[] { Lbl("Kỳ gốc - từ ngày:"), dtpFrom, Lbl("đến ngày:"), dtpTo, btnLoad });
            lblBaseline = new Label
            {
                Name = "lblBaseline",
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(10, 4, 10, 4),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            // ---------- cột trái: ô nhập ----------
            chkPrice = Chk("chkPrice", "A. Giá bán dự kiến (% thay đổi)");
            nudPrice = Nud("nudPrice", WhatIfLimits.MinPricePercent, WhatIfLimits.MaxPricePercent, 5);
            chkDiscount = Chk("chkDiscount", "B. Discount (% giảm giá)");
            nudDiscount = Nud("nudDiscount", WhatIfLimits.MinDiscountPercent, WhatIfLimits.MaxDiscountPercent, 10);
            chkCost = Chk("chkCost", "C. Chi phí nguyên liệu (% thay đổi)");
            nudCost = Nud("nudCost", WhatIfLimits.MinCostPercent, WhatIfLimits.MaxCostPercent, 10);
            chkCustomers = Chk("chkCustomers", "D. Số lượng khách (% thay đổi)");
            nudCustomers = Nud("nudCustomers", WhatIfLimits.MinCustomerPercent, WhatIfLimits.MaxCustomerPercent, 20);
            nudElasticity = Nud("nudElasticity", WhatIfLimits.MinElasticity, WhatIfLimits.MaxElasticity,
                WhatIfLimits.DefaultElasticity, decimals: 2, step: 0.1m);
            lblFormula = new Label
            {
                Name = "lblFormula",
                AutoSize = true,
                MaximumSize = new Size(390, 0),
                ForeColor = Color.DimGray,
                Margin = new Padding(3, 12, 3, 12),
                Text = "Giá ròng = giá × (1 + %giá) × (1 − %discount).\n" +
                       "Lượng bán đổi = độ co giãn × %giá ròng đổi, nhân thêm %khách.\n" +
                       "Giá vốn đổi theo lượng bán và %chi phí nguyên liệu."
            };
            btnCalc = new Button { Name = "btnCalc", Text = "Tính dự kiến", AutoSize = true, Padding = new Padding(14, 4, 14, 4) };

            pnlInput = new FlowLayoutPanel
            {
                Name = "pnlInput",
                Dock = DockStyle.Left,
                Width = 440,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            pnlInput.Controls.AddRange(new Control[]
            {
                Row(chkPrice, nudPrice, Lbl("%")),
                Row(chkDiscount, nudDiscount, Lbl("%")),
                Row(chkCost, nudCost, Lbl("%")),
                Row(chkCustomers, nudCustomers, Lbl("%")),
                Row(Lbl("E. Độ co giãn cầu (giả định chung)"), nudElasticity),
                lblFormula,
                btnCalc
            });

            // ---------- tab 1: so sánh với kỳ gốc ----------
            lblSummary = new Label
            {
                Name = "lblSummary",
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(8, 6, 0, 6),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };
            dgvMetrics = NewGrid("dgvMetrics",
                Col("Name", "Chỉ số", 110), Col("Previous", "Kỳ gốc", 80, true),
                Col("Forecast", "Dự kiến", 80, true), Col("Delta", "Chênh lệch", 110, true));
            dgvMetrics.Dock = DockStyle.Top;
            dgvMetrics.Height = 175;
            plotMain = Plot("plotMain");

            tabResult = new TabPage("So sánh với kỳ gốc") { Name = "tabResult" };
            tabResult.Controls.Add(plotMain);      // Fill thêm trước, Top thêm sau (nằm trên)
            tabResult.Controls.Add(dgvMetrics);
            tabResult.Controls.Add(lblSummary);

            // ---------- tab 2: từng yếu tố ----------
            plotPrice = Plot("plotPrice");
            plotDiscount = Plot("plotDiscount");
            plotCost = Plot("plotCost");
            plotCustomers = Plot("plotCustomers");
            grpPrice = Box("grpPrice", "Giá bán", plotPrice);
            grpDiscount = Box("grpDiscount", "Discount", plotDiscount);
            grpCost = Box("grpCost", "Chi phí nguyên liệu", plotCost);
            grpCustomers = Box("grpCustomers", "Số lượng khách", plotCustomers);

            tlpFactors = new TableLayoutPanel { Name = "tlpFactors", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(6) };
            tlpFactors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFactors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFactors.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFactors.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFactors.Controls.Add(grpPrice, 0, 0);
            tlpFactors.Controls.Add(grpDiscount, 1, 0);
            tlpFactors.Controls.Add(grpCost, 0, 1);
            tlpFactors.Controls.Add(grpCustomers, 1, 1);

            tabFactors = new TabPage("Từng yếu tố") { Name = "tabFactors" };
            tabFactors.Controls.Add(tlpFactors);

            tabMain = new TabControl { Name = "tabMain", Dock = DockStyle.Fill };
            tabMain.Controls.AddRange(new Control[] { tabResult, tabFactors });

            // ---------- form (Fill thêm trước, Left rồi Top thêm sau) ----------
            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 780);
            MinimumSize = new Size(1100, 640);
            Controls.Add(tabMain);
            Controls.Add(pnlInput);
            Controls.Add(lblBaseline);
            Controls.Add(pnlPeriod);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "SimulationForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mô phỏng what-if";
            ResumeLayout(false);
            PerformLayout();
        }

        // ---------- helper dựng giao diện (không liên quan dữ liệu) ----------
        private static Label Lbl(string text)
            => new() { Text = text, AutoSize = true, Margin = new Padding(6, 7, 3, 0) };

        private static CheckBox Chk(string name, string text)
            => new() { Name = name, Text = text, AutoSize = false, Width = 270, Height = 24, Checked = true, Margin = new Padding(3, 6, 3, 3) };

        private static NumericUpDown Nud(string name, decimal min, decimal max, decimal value, int decimals = 1, decimal step = 1)
            => new() { Name = name, Minimum = min, Maximum = max, Value = value, DecimalPlaces = decimals, Increment = step, Width = 80 };

        private static FlowLayoutPanel Row(params Control[] controls)
        {
            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 2) };
            row.Controls.AddRange(controls);
            return row;
        }

        private static ScottPlot.WinForms.FormsPlot Plot(string name)
            => new() { Name = name, Dock = DockStyle.Fill };

        private static GroupBox Box(string name, string text, Control child)
        {
            var box = new GroupBox { Name = name, Text = text, Dock = DockStyle.Fill };
            box.Controls.Add(child);
            return box;
        }

        private static DataGridViewTextBoxColumn Col(string property, string header, float weight = 100, bool right = false)
            => new()
            {
                Name = "col" + property,
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight,
                DefaultCellStyle = { Alignment = right ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.NotSet }
            };

        private static DataGridView NewGrid(string name, params DataGridViewColumn[] columns)
        {
            var g = new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,   // cột đã khai báo sẵn
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.None
            };
            g.Columns.AddRange(columns);
            return g;
        }
        #endregion

        // ---- khung chung ----
        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel pnlPeriod;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnLoad;
        private Label lblBaseline;
        private TabControl tabMain;
        private TabPage tabResult;
        private TabPage tabFactors;

        // ---- ô nhập ----
        private FlowLayoutPanel pnlInput;
        private CheckBox chkPrice;
        private NumericUpDown nudPrice;
        private CheckBox chkDiscount;
        private NumericUpDown nudDiscount;
        private CheckBox chkCost;
        private NumericUpDown nudCost;
        private CheckBox chkCustomers;
        private NumericUpDown nudCustomers;
        private NumericUpDown nudElasticity;
        private Label lblFormula;
        private Button btnCalc;

        // ---- kết quả ----
        private Label lblSummary;
        private DataGridView dgvMetrics;
        private ScottPlot.WinForms.FormsPlot plotMain;

        // ---- từng yếu tố ----
        private TableLayoutPanel tlpFactors;
        private GroupBox grpPrice;
        private GroupBox grpDiscount;
        private GroupBox grpCost;
        private GroupBox grpCustomers;
        private ScottPlot.WinForms.FormsPlot plotPrice;
        private ScottPlot.WinForms.FormsPlot plotDiscount;
        private ScottPlot.WinForms.FormsPlot plotCost;
        private ScottPlot.WinForms.FormsPlot plotCustomers;
    }
}