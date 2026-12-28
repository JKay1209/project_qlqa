namespace Client.Layout.Kitchen;

partial class KitchenCard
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
        pnlHeader = new Panel();
        lblTable = new Label();
        lblOrder = new Label();
        lblStatus = new Label();
        lblDish = new Label();
        lblNote = new Label();
        pnlActions = new Panel();
        btnStart = new Button();
        btnReady = new Button();
        btnCancel = new Button();
        pnlHeader.SuspendLayout();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // pnlHeader
        pnlHeader.BackColor = Color.WhiteSmoke;
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(438, 40);
        pnlHeader.Controls.Add(lblTable);
        pnlHeader.Controls.Add(lblOrder);
        pnlHeader.Controls.Add(lblStatus);
        // lblTable
        lblTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTable.AutoEllipsis = true;
        lblTable.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTable.ForeColor = Color.FromArgb(82, 46, 24);
        lblTable.Text = "Bàn 01";
        lblTable.TextAlign = ContentAlignment.MiddleLeft;
        lblTable.UseMnemonic = false;
        lblTable.Location = new Point(14, 0);
        lblTable.Name = "lblTable";
        lblTable.Size = new Size(178, 40);
        // lblOrder
        lblOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblOrder.ForeColor = Color.FromArgb(122, 74, 42);
        lblOrder.Text = "#123   •   12:30";
        lblOrder.TextAlign = ContentAlignment.MiddleCenter;
        lblOrder.Location = new Point(196, 0);
        lblOrder.Name = "lblOrder";
        lblOrder.Size = new Size(128, 40);
        // lblStatus
        lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblStatus.BackColor = Color.FromArgb(230, 224, 218);
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(82, 46, 24);
        lblStatus.Text = "Chờ nấu";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        lblStatus.Location = new Point(330, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(108, 40);
        // lblDish
        lblDish.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDish.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblDish.ForeColor = Color.FromArgb(82, 46, 24);
        lblDish.Text = "2 × Tên món";
        lblDish.UseMnemonic = false;
        lblDish.Location = new Point(14, 52);
        lblDish.Name = "lblDish";
        lblDish.Size = new Size(410, 24);
        // lblNote
        lblNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblNote.ForeColor = Color.FromArgb(122, 74, 42);
        lblNote.Text = "Ghi chú";
        lblNote.UseMnemonic = false;
        lblNote.Location = new Point(14, 80);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(410, 20);
        // pnlActions
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.TabIndex = 0;
        pnlActions.Location = new Point(0, 112);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(438, 48);
        pnlActions.Controls.Add(btnStart);
        pnlActions.Controls.Add(btnReady);
        pnlActions.Controls.Add(btnCancel);
        // btnStart
        btnStart.BackColor = Color.FromArgb(122, 74, 42);
        btnStart.Cursor = Cursors.Hand;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.TabIndex = 0;
        btnStart.Text = "Bắt đầu nấu";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;
        btnStart.Location = new Point(14, 0);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(124, 34);
        // btnReady
        btnReady.BackColor = Color.SeaGreen;
        btnReady.Cursor = Cursors.Hand;
        btnReady.FlatAppearance.BorderSize = 0;
        btnReady.FlatStyle = FlatStyle.Flat;
        btnReady.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnReady.ForeColor = Color.White;
        btnReady.TabIndex = 1;
        btnReady.Text = "Đã xong";
        btnReady.UseVisualStyleBackColor = false;
        btnReady.Click += btnReady_Click;
        btnReady.Location = new Point(146, 0);
        btnReady.Name = "btnReady";
        btnReady.Size = new Size(124, 34);
        // btnCancel
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.BackColor = Color.FromArgb(245, 183, 177);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(120, 40, 31);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Hủy món";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;
        btnCancel.Location = new Point(314, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 34);
        // KitchenCard
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(pnlHeader);
        Controls.Add(lblDish);
        Controls.Add(lblNote);
        Controls.Add(pnlActions);
        Font = new Font("Segoe UI", 10F);
        Margin = new Padding(8);
        Name = "KitchenCard";
        Size = new Size(440, 162);
        pnlHeader.ResumeLayout(false);
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTable;
    private Label lblOrder;
    private Label lblStatus;
    private Label lblDish;
    private Label lblNote;
    private Panel pnlActions;
    private Button btnStart;
    private Button btnReady;
    private Button btnCancel;
}
