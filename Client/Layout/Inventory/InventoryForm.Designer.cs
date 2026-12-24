namespace Client.Layout.Inventory
{
    partial class InventoryForm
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
            btnRefresh = new Button();
            lblAlert = new Label();
            lblSummary = new Label();
            plotStock = new ScottPlot.WinForms.FormsPlot();
            txtIngName = new TextBox();
            txtIngUnit = new TextBox();
            nudIngMin = new NumericUpDown();
            cmbIngSupplier = new ComboBox();
            btnSaveIngredient = new Button();
            btnNewIngredient = new Button();
            btnDeleteIngredient = new Button();
            pnlIngEdit = new FlowLayoutPanel();
            tlpStock = new TableLayoutPanel();
            tabStock = new TabPage();
            cmbIngredient = new ComboBox();
            cmbType = new ComboBox();
            nudQty = new NumericUpDown();
            nudCost = new NumericUpDown();
            cmbMoveSupplier = new ComboBox();
            txtNote = new TextBox();
            btnMove = new Button();
            pnlMove = new FlowLayoutPanel();
            tabMove = new TabPage();
            txtSupName = new TextBox();
            txtSupPhone = new TextBox();
            txtSupAddress = new TextBox();
            btnSaveSupplier = new Button();
            btnNewSupplier = new Button();
            pnlSupEdit = new FlowLayoutPanel();
            tabSupplier = new TabPage();
            tabMain = new TabControl();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudIngMin).BeginInit();
            pnlIngEdit.SuspendLayout();
            tlpStock.SuspendLayout();
            tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).BeginInit();
            pnlMove.SuspendLayout();
            tabMove.SuspendLayout();
            pnlSupEdit.SuspendLayout();
            tabSupplier.SuspendLayout();
            tabMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblAlert);
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(229, 133);
            pnlTop.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(3, 4);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(86, 31);
            btnRefresh.TabIndex = 0;
            // 
            // lblAlert
            // 
            lblAlert.Location = new Point(95, 0);
            lblAlert.Name = "lblAlert";
            lblAlert.Size = new Size(114, 31);
            lblAlert.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.Location = new Point(0, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(114, 31);
            lblSummary.TabIndex = 1;
            // 
            // plotStock
            // 
            plotStock.Location = new Point(106, 4);
            plotStock.Margin = new Padding(3, 4, 3, 4);
            plotStock.Name = "plotStock";
            plotStock.Size = new Size(119, 1);
            plotStock.TabIndex = 0;
            // 
            // txtIngName
            // 
            txtIngName.Location = new Point(3, 4);
            txtIngName.Margin = new Padding(3, 4, 3, 4);
            txtIngName.Name = "txtIngName";
            txtIngName.Size = new Size(114, 27);
            txtIngName.TabIndex = 0;
            // 
            // txtIngUnit
            // 
            txtIngUnit.Location = new Point(3, 39);
            txtIngUnit.Margin = new Padding(3, 4, 3, 4);
            txtIngUnit.Name = "txtIngUnit";
            txtIngUnit.Size = new Size(114, 27);
            txtIngUnit.TabIndex = 1;
            // 
            // nudIngMin
            // 
            nudIngMin.Location = new Point(3, 74);
            nudIngMin.Margin = new Padding(3, 4, 3, 4);
            nudIngMin.Name = "nudIngMin";
            nudIngMin.Size = new Size(137, 27);
            nudIngMin.TabIndex = 2;
            // 
            // cmbIngSupplier
            // 
            cmbIngSupplier.Location = new Point(3, 109);
            cmbIngSupplier.Margin = new Padding(3, 4, 3, 4);
            cmbIngSupplier.Name = "cmbIngSupplier";
            cmbIngSupplier.Size = new Size(138, 28);
            cmbIngSupplier.TabIndex = 3;
            // 
            // btnSaveIngredient
            // 
            btnSaveIngredient.Location = new Point(3, 145);
            btnSaveIngredient.Margin = new Padding(3, 4, 3, 4);
            btnSaveIngredient.Name = "btnSaveIngredient";
            btnSaveIngredient.Size = new Size(86, 31);
            btnSaveIngredient.TabIndex = 4;
            // 
            // btnNewIngredient
            // 
            btnNewIngredient.Location = new Point(95, 145);
            btnNewIngredient.Margin = new Padding(3, 4, 3, 4);
            btnNewIngredient.Name = "btnNewIngredient";
            btnNewIngredient.Size = new Size(86, 31);
            btnNewIngredient.TabIndex = 5;
            // 
            // btnDeleteIngredient
            // 
            btnDeleteIngredient.Location = new Point(3, 184);
            btnDeleteIngredient.Margin = new Padding(3, 4, 3, 4);
            btnDeleteIngredient.Name = "btnDeleteIngredient";
            btnDeleteIngredient.Size = new Size(86, 31);
            btnDeleteIngredient.TabIndex = 6;
            // 
            // pnlIngEdit
            // 
            tlpStock.SetColumnSpan(pnlIngEdit, 2);
            pnlIngEdit.Controls.Add(txtIngName);
            pnlIngEdit.Controls.Add(txtIngUnit);
            pnlIngEdit.Controls.Add(nudIngMin);
            pnlIngEdit.Controls.Add(cmbIngSupplier);
            pnlIngEdit.Controls.Add(btnSaveIngredient);
            pnlIngEdit.Controls.Add(btnNewIngredient);
            pnlIngEdit.Controls.Add(btnDeleteIngredient);
            pnlIngEdit.Location = new Point(3, -4);
            pnlIngEdit.Margin = new Padding(3, 4, 3, 4);
            pnlIngEdit.Name = "pnlIngEdit";
            pnlIngEdit.Size = new Size(222, 133);
            pnlIngEdit.TabIndex = 1;
            // 
            // tlpStock
            // 
            tlpStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpStock.Controls.Add(plotStock, 1, 0);
            tlpStock.Controls.Add(pnlIngEdit, 0, 1);
            tlpStock.Location = new Point(0, 0);
            tlpStock.Margin = new Padding(3, 4, 3, 4);
            tlpStock.Name = "tlpStock";
            tlpStock.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStock.RowStyles.Add(new RowStyle());
            tlpStock.Size = new Size(229, 133);
            tlpStock.TabIndex = 0;
            // 
            // tabStock
            // 
            tabStock.Controls.Add(tlpStock);
            tabStock.Location = new Point(4, 29);
            tabStock.Margin = new Padding(3, 4, 3, 4);
            tabStock.Name = "tabStock";
            tabStock.Size = new Size(221, 100);
            tabStock.TabIndex = 0;
            tabStock.Text = "Tồn kho & biểu đồ";
            // 
            // cmbIngredient
            // 
            cmbIngredient.Location = new Point(3, 4);
            cmbIngredient.Margin = new Padding(3, 4, 3, 4);
            cmbIngredient.Name = "cmbIngredient";
            cmbIngredient.Size = new Size(138, 28);
            cmbIngredient.TabIndex = 0;
            // 
            // cmbType
            // 
            cmbType.Location = new Point(3, 40);
            cmbType.Margin = new Padding(3, 4, 3, 4);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(138, 28);
            cmbType.TabIndex = 1;
            // 
            // nudQty
            // 
            nudQty.Location = new Point(3, 76);
            nudQty.Margin = new Padding(3, 4, 3, 4);
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(137, 27);
            nudQty.TabIndex = 2;
            // 
            // nudCost
            // 
            nudCost.Location = new Point(3, 111);
            nudCost.Margin = new Padding(3, 4, 3, 4);
            nudCost.Name = "nudCost";
            nudCost.Size = new Size(137, 27);
            nudCost.TabIndex = 3;
            // 
            // cmbMoveSupplier
            // 
            cmbMoveSupplier.Location = new Point(3, 146);
            cmbMoveSupplier.Margin = new Padding(3, 4, 3, 4);
            cmbMoveSupplier.Name = "cmbMoveSupplier";
            cmbMoveSupplier.Size = new Size(138, 28);
            cmbMoveSupplier.TabIndex = 4;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(3, 182);
            txtNote.Margin = new Padding(3, 4, 3, 4);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(114, 27);
            txtNote.TabIndex = 5;
            // 
            // btnMove
            // 
            btnMove.Location = new Point(123, 182);
            btnMove.Margin = new Padding(3, 4, 3, 4);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(86, 31);
            btnMove.TabIndex = 6;
            // 
            // pnlMove
            // 
            pnlMove.Controls.Add(cmbIngredient);
            pnlMove.Controls.Add(cmbType);
            pnlMove.Controls.Add(nudQty);
            pnlMove.Controls.Add(nudCost);
            pnlMove.Controls.Add(cmbMoveSupplier);
            pnlMove.Controls.Add(txtNote);
            pnlMove.Controls.Add(btnMove);
            pnlMove.Location = new Point(0, 0);
            pnlMove.Margin = new Padding(3, 4, 3, 4);
            pnlMove.Name = "pnlMove";
            pnlMove.Size = new Size(229, 133);
            pnlMove.TabIndex = 0;
            // 
            // tabMove
            // 
            tabMove.Controls.Add(pnlMove);
            tabMove.Location = new Point(4, 29);
            tabMove.Margin = new Padding(3, 4, 3, 4);
            tabMove.Name = "tabMove";
            tabMove.Size = new Size(224, 100);
            tabMove.TabIndex = 1;
            tabMove.Text = "Nhập / xuất kho";
            // 
            // txtSupName
            // 
            txtSupName.Location = new Point(3, 4);
            txtSupName.Margin = new Padding(3, 4, 3, 4);
            txtSupName.Name = "txtSupName";
            txtSupName.Size = new Size(114, 27);
            txtSupName.TabIndex = 0;
            // 
            // txtSupPhone
            // 
            txtSupPhone.Location = new Point(3, 39);
            txtSupPhone.Margin = new Padding(3, 4, 3, 4);
            txtSupPhone.Name = "txtSupPhone";
            txtSupPhone.Size = new Size(114, 27);
            txtSupPhone.TabIndex = 1;
            // 
            // txtSupAddress
            // 
            txtSupAddress.Location = new Point(3, 74);
            txtSupAddress.Margin = new Padding(3, 4, 3, 4);
            txtSupAddress.Name = "txtSupAddress";
            txtSupAddress.Size = new Size(114, 27);
            txtSupAddress.TabIndex = 2;
            // 
            // btnSaveSupplier
            // 
            btnSaveSupplier.Location = new Point(123, 74);
            btnSaveSupplier.Margin = new Padding(3, 4, 3, 4);
            btnSaveSupplier.Name = "btnSaveSupplier";
            btnSaveSupplier.Size = new Size(86, 31);
            btnSaveSupplier.TabIndex = 3;
            // 
            // btnNewSupplier
            // 
            btnNewSupplier.Location = new Point(3, 113);
            btnNewSupplier.Margin = new Padding(3, 4, 3, 4);
            btnNewSupplier.Name = "btnNewSupplier";
            btnNewSupplier.Size = new Size(86, 31);
            btnNewSupplier.TabIndex = 4;
            // 
            // pnlSupEdit
            // 
            pnlSupEdit.Controls.Add(txtSupName);
            pnlSupEdit.Controls.Add(txtSupPhone);
            pnlSupEdit.Controls.Add(txtSupAddress);
            pnlSupEdit.Controls.Add(btnSaveSupplier);
            pnlSupEdit.Controls.Add(btnNewSupplier);
            pnlSupEdit.Location = new Point(0, 0);
            pnlSupEdit.Margin = new Padding(3, 4, 3, 4);
            pnlSupEdit.Name = "pnlSupEdit";
            pnlSupEdit.Size = new Size(229, 133);
            pnlSupEdit.TabIndex = 0;
            // 
            // tabSupplier
            // 
            tabSupplier.Controls.Add(pnlSupEdit);
            tabSupplier.Location = new Point(4, 29);
            tabSupplier.Margin = new Padding(3, 4, 3, 4);
            tabSupplier.Name = "tabSupplier";
            tabSupplier.Size = new Size(224, 100);
            tabSupplier.TabIndex = 2;
            tabSupplier.Text = "Nhà cung cấp";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabStock);
            tabMain.Controls.Add(tabMove);
            tabMain.Controls.Add(tabSupplier);
            tabMain.Location = new Point(0, 0);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(229, 133);
            tabMain.TabIndex = 0;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 907);
            Controls.Add(tabMain);
            Controls.Add(lblSummary);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1117, 731);
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kho nguyên liệu";
            pnlTop.Dock = lblSummary.Dock = DockStyle.Top;
            pnlTop.Height = 48;
            pnlTop.Padding = new Padding(6);
            lblSummary.Height = 38;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblAlert.AutoSize = true;
            tabMain.Dock = tlpStock.Dock = plotStock.Dock = DockStyle.Fill;
            tlpStock.ColumnCount = tlpStock.RowCount = 2;
            tlpStock.RowStyles[1] = new RowStyle(SizeType.Absolute, 106);
            tlpStock.SetColumnSpan(pnlIngEdit, 2);
            dgvStock = NewGrid("dgvStock", Col("Name", "Nguyên liệu", 150), Col("Unit", "Đơn vị"),
                Col("Quantity", "Tồn"), Col("Min", "Tối thiểu"), Col("Supplier", "Nhà cung cấp"), Col("Status", "Trạng thái"));
            dgvMovements = NewGrid("dgvMovements", Col("Time", "Thời gian"), Col("Type", "Loại"),
                Col("Ingredient", "Nguyên liệu"), Col("Quantity", "Số lượng"), Col("Cost", "Chi phí"),
                Col("Supplier", "Nhà cung cấp"), Col("Staff", "Nhân viên"), Col("Note", "Ghi chú"));
            dgvSuppliers = NewGrid("dgvSuppliers", Col("Name", "Nhà cung cấp"), Col("Phone", "Điện thoại"), Col("Address", "Địa chỉ"));
            tlpStock.Controls.Add(dgvStock, 0, 0);
            tabMove.Controls.Add(dgvMovements);
            tabSupplier.Controls.Add(dgvSuppliers);
            dgvMovements.BringToFront();
            dgvSuppliers.BringToFront();
            pnlIngEdit.Dock = DockStyle.Fill;
            pnlMove.Dock = pnlSupEdit.Dock = DockStyle.Top;
            pnlMove.Height = pnlSupEdit.Height = 110;
            nudQty.Maximum = nudIngMin.Maximum = Shared.Constants.InventoryLimits.MaxQuantity;
            nudQty.DecimalPlaces = nudIngMin.DecimalPlaces = 3;
            nudCost.Maximum = Shared.Constants.InventoryLimits.MaxUnitCost;
            foreach (var box in new[] { cmbIngSupplier, cmbIngredient, cmbMoveSupplier, cmbType })
                box.DropDownStyle = ComboBoxStyle.DropDownList;
            btnRefresh.Text = "Tải lại";
            btnNewIngredient.Text = btnNewSupplier.Text = "Tạo mới";
            btnSaveIngredient.Text = btnSaveSupplier.Text = "Lưu";
            btnDeleteIngredient.Text = "Xóa";
            btnMove.Text = "Ghi sổ";
            void Fields(FlowLayoutPanel panel, params (string Label, Control Input)[] fields)
            {
                panel.AutoScroll = true;
                panel.Padding = new Padding(4);
                panel.Controls.Clear();
                foreach (var (label, input) in fields)
                {
                    if (label.Length > 0) panel.Controls.Add(Lbl(label));
                    panel.Controls.Add(input);
                }
            }
            Fields(pnlIngEdit, ("Tên", txtIngName), ("Đơn vị", txtIngUnit), ("Tối thiểu", nudIngMin),
                ("Nhà cung cấp", cmbIngSupplier), ("", btnSaveIngredient), ("", btnNewIngredient), ("", btnDeleteIngredient));
            Fields(pnlMove, ("Nguyên liệu", cmbIngredient), ("Loại", cmbType), ("Số lượng", nudQty),
                ("Đơn giá", nudCost), ("Nhà cung cấp", cmbMoveSupplier), ("Ghi chú", txtNote), ("", btnMove));
            Fields(pnlSupEdit, ("Tên", txtSupName), ("Điện thoại", txtSupPhone), ("Địa chỉ", txtSupAddress),
                ("", btnSaveSupplier), ("", btnNewSupplier));
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudIngMin).EndInit();
            pnlIngEdit.ResumeLayout(false);
            pnlIngEdit.PerformLayout();
            tlpStock.ResumeLayout(false);
            tabStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).EndInit();
            pnlMove.ResumeLayout(false);
            pnlMove.PerformLayout();
            tabMove.ResumeLayout(false);
            pnlSupEdit.ResumeLayout(false);
            pnlSupEdit.PerformLayout();
            tabSupplier.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ---------- helper dựng giao diện (không liên quan dữ liệu) ----------
        private static Label Lbl(string text)
            => new() { Text = text, AutoSize = true, Margin = new Padding(10, 7, 3, 0) };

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
        private FlowLayoutPanel pnlTop;
        private Button btnRefresh;
        private Label lblAlert;
        private Label lblSummary;
        private TabControl tabMain;
        private TabPage tabStock;
        private TabPage tabMove;
        private TabPage tabSupplier;

        // ---- tab tồn kho ----
        private TableLayoutPanel tlpStock;
        private DataGridView dgvStock;
        private ScottPlot.WinForms.FormsPlot plotStock;
        private FlowLayoutPanel pnlIngEdit;
        private TextBox txtIngName;
        private TextBox txtIngUnit;
        private NumericUpDown nudIngMin;
        private ComboBox cmbIngSupplier;
        private Button btnSaveIngredient;
        private Button btnNewIngredient;
        private Button btnDeleteIngredient;

        // ---- tab nhập / xuất ----
        private FlowLayoutPanel pnlMove;
        private ComboBox cmbIngredient;
        private ComboBox cmbType;
        private NumericUpDown nudQty;
        private NumericUpDown nudCost;
        private ComboBox cmbMoveSupplier;
        private TextBox txtNote;
        private Button btnMove;
        private DataGridView dgvMovements;

        // ---- tab nhà cung cấp ----
        private DataGridView dgvSuppliers;
        private FlowLayoutPanel pnlSupEdit;
        private TextBox txtSupName;
        private TextBox txtSupPhone;
        private TextBox txtSupAddress;
        private Button btnSaveSupplier;
        private Button btnNewSupplier;
    }
}
