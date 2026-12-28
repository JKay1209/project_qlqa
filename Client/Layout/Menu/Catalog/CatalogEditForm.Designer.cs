namespace Client.Layout.Menu;

partial class CatalogEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblScope = new Label();
        cboScope = new ComboBox();
        lblAmount = new Label();
        numAmount = new NumericUpDown();
        lblStatus = new Label();
        chkActive = new CheckBox();
        lblStart = new Label();
        dtStart = new DateTimePicker();
        lblEnd = new Label();
        dtEnd = new DateTimePicker();
        pnlActions = new Panel();
        btnSave = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.BackColor = Color.FromArgb(122, 74, 42);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "THÊM KHUYẾN MÃI";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(490, 56);
        // lblName
        lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(82, 46, 24);
        lblName.Text = "Tên";
        lblName.TextAlign = ContentAlignment.MiddleLeft;
        lblName.Location = new Point(22, 78);
        lblName.Name = "lblName";
        lblName.Size = new Size(136, 26);
        // txtName
        txtName.TabIndex = 0;
        txtName.Location = new Point(162, 78);
        txtName.Name = "txtName";
        txtName.Size = new Size(306, 26);
        // lblScope
        lblScope.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblScope.ForeColor = Color.FromArgb(82, 46, 24);
        lblScope.Text = "Áp dụng";
        lblScope.TextAlign = ContentAlignment.MiddleLeft;
        lblScope.Location = new Point(22, 122);
        lblScope.Name = "lblScope";
        lblScope.Size = new Size(136, 26);
        // cboScope
        cboScope.DropDownStyle = ComboBoxStyle.DropDownList;
        cboScope.TabIndex = 1;
        cboScope.Location = new Point(162, 122);
        cboScope.Name = "cboScope";
        cboScope.Size = new Size(306, 26);
        // lblAmount
        lblAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAmount.ForeColor = Color.FromArgb(82, 46, 24);
        lblAmount.Text = "Giảm (%)";
        lblAmount.TextAlign = ContentAlignment.MiddleLeft;
        lblAmount.Location = new Point(22, 166);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(136, 26);
        // numAmount
        numAmount.ThousandsSeparator = true;
        numAmount.TabIndex = 2;
        numAmount.Location = new Point(162, 166);
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(306, 26);
        // lblStatus
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(82, 46, 24);
        lblStatus.Text = "Trạng thái";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Location = new Point(22, 210);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(136, 26);
        // chkActive
        chkActive.Text = "Đang hoạt động";
        chkActive.TabIndex = 3;
        chkActive.Location = new Point(162, 210);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(306, 26);
        // lblStart
        lblStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStart.ForeColor = Color.FromArgb(82, 46, 24);
        lblStart.Text = "Bắt đầu";
        lblStart.TextAlign = ContentAlignment.MiddleLeft;
        lblStart.Location = new Point(22, 254);
        lblStart.Name = "lblStart";
        lblStart.Size = new Size(136, 26);
        // dtStart
        dtStart.CustomFormat = "dd/MM/yyyy HH:mm";
        dtStart.Format = DateTimePickerFormat.Custom;
        dtStart.TabIndex = 4;
        dtStart.Location = new Point(162, 254);
        dtStart.Name = "dtStart";
        dtStart.Size = new Size(306, 26);
        // lblEnd
        lblEnd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEnd.ForeColor = Color.FromArgb(82, 46, 24);
        lblEnd.Text = "Kết thúc";
        lblEnd.TextAlign = ContentAlignment.MiddleLeft;
        lblEnd.Location = new Point(22, 298);
        lblEnd.Name = "lblEnd";
        lblEnd.Size = new Size(136, 26);
        // dtEnd
        dtEnd.CustomFormat = "dd/MM/yyyy HH:mm";
        dtEnd.Format = DateTimePickerFormat.Custom;
        dtEnd.TabIndex = 5;
        dtEnd.Location = new Point(162, 298);
        dtEnd.Name = "dtEnd";
        dtEnd.Size = new Size(306, 26);
        // pnlActions
        pnlActions.BackColor = Color.WhiteSmoke;
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.TabIndex = 6;
        pnlActions.Location = new Point(0, 342);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(490, 68);
        pnlActions.Controls.Add(btnCancel);
        pnlActions.Controls.Add(btnSave);
        // btnSave
        btnSave.BackColor = Color.FromArgb(122, 74, 42);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.TabIndex = 0;
        btnSave.Text = "Lưu";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        btnSave.Location = new Point(354, 15);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(114, 38);
        // btnCancel
        btnCancel.BackColor = Color.FromArgb(230, 224, 218);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(82, 46, 24);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Hủy";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Location = new Point(230, 15);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(114, 38);
        // CatalogEditForm
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(490, 410);
        Controls.Add(lblTitle);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblScope);
        Controls.Add(cboScope);
        Controls.Add(lblAmount);
        Controls.Add(numAmount);
        Controls.Add(lblStatus);
        Controls.Add(chkActive);
        Controls.Add(lblStart);
        Controls.Add(dtStart);
        Controls.Add(lblEnd);
        Controls.Add(dtEnd);
        Controls.Add(pnlActions);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CatalogEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm khuyến mãi";
        FormClosing += CatalogEditForm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private Label lblScope;
    private ComboBox cboScope;
    private Label lblAmount;
    private NumericUpDown numAmount;
    private Label lblStatus;
    private CheckBox chkActive;
    private Label lblStart;
    private DateTimePicker dtStart;
    private Label lblEnd;
    private DateTimePicker dtEnd;
    private Panel pnlActions;
    private Button btnSave;
    private Button btnCancel;
}
