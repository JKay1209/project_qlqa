namespace Client.Layout.Kitchen;

partial class KitchenForm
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
        pnlToolbar = new Panel();
        btnAll = new Button();
        btnPending = new Button();
        btnCooking = new Button();
        btnReady = new Button();
        pnlBody = new Panel();
        flpTickets = new FlowLayoutPanel();
        lblEmpty = new Label();
        pnlToolbar.SuspendLayout();
        pnlBody.SuspendLayout();
        SuspendLayout();
        // lblTitle
        lblTitle.BackColor = Color.FromArgb(122, 74, 42);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Size = new Size(1000, 60);
        lblTitle.Text = "BẾP - PHIẾU GỌI MÓN";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Name = "lblTitle";
        // pnlToolbar
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.BorderStyle = BorderStyle.FixedSingle;
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 60);
        pnlToolbar.Size = new Size(1000, 54);
        pnlToolbar.TabIndex = 0;
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Controls.Add(btnAll);
        pnlToolbar.Controls.Add(btnPending);
        pnlToolbar.Controls.Add(btnCooking);
        pnlToolbar.Controls.Add(btnReady);
        // btnAll
        btnAll.BackColor = Color.FromArgb(122, 74, 42);
        btnAll.Cursor = Cursors.Hand;
        btnAll.FlatAppearance.BorderSize = 0;
        btnAll.FlatStyle = FlatStyle.Flat;
        btnAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAll.ForeColor = Color.White;
        btnAll.Location = new Point(18, 8);
        btnAll.Size = new Size(140, 36);
        btnAll.TabIndex = 0;
        btnAll.Text = "Tất cả";
        btnAll.UseVisualStyleBackColor = false;
        btnAll.Click += btnAll_Click;
        btnAll.Name = "btnAll";
        // btnPending
        btnPending.BackColor = Color.FromArgb(230, 224, 218);
        btnPending.Cursor = Cursors.Hand;
        btnPending.FlatAppearance.BorderSize = 0;
        btnPending.FlatStyle = FlatStyle.Flat;
        btnPending.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPending.ForeColor = Color.FromArgb(82, 46, 24);
        btnPending.Location = new Point(166, 8);
        btnPending.Size = new Size(140, 36);
        btnPending.TabIndex = 1;
        btnPending.Text = "Chờ nấu";
        btnPending.UseVisualStyleBackColor = false;
        btnPending.Click += btnPending_Click;
        btnPending.Name = "btnPending";
        // btnCooking
        btnCooking.BackColor = Color.FromArgb(230, 224, 218);
        btnCooking.Cursor = Cursors.Hand;
        btnCooking.FlatAppearance.BorderSize = 0;
        btnCooking.FlatStyle = FlatStyle.Flat;
        btnCooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCooking.ForeColor = Color.FromArgb(82, 46, 24);
        btnCooking.Location = new Point(314, 8);
        btnCooking.Size = new Size(140, 36);
        btnCooking.TabIndex = 2;
        btnCooking.Text = "Đang nấu";
        btnCooking.UseVisualStyleBackColor = false;
        btnCooking.Click += btnCooking_Click;
        btnCooking.Name = "btnCooking";
        // btnReady
        btnReady.BackColor = Color.FromArgb(230, 224, 218);
        btnReady.Cursor = Cursors.Hand;
        btnReady.FlatAppearance.BorderSize = 0;
        btnReady.FlatStyle = FlatStyle.Flat;
        btnReady.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReady.ForeColor = Color.FromArgb(82, 46, 24);
        btnReady.Location = new Point(462, 8);
        btnReady.Size = new Size(140, 36);
        btnReady.TabIndex = 3;
        btnReady.Text = "Đã xong";
        btnReady.UseVisualStyleBackColor = false;
        btnReady.Click += btnReady_Click;
        btnReady.Name = "btnReady";
        // pnlBody
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 114);
        pnlBody.Padding = new Padding(10, 8, 10, 8);
        pnlBody.Size = new Size(1000, 532);
        pnlBody.TabIndex = 1;
        pnlBody.Name = "pnlBody";
        pnlBody.Controls.Add(lblEmpty);
        pnlBody.Controls.Add(flpTickets);
        // flpTickets
        flpTickets.AutoScroll = true;
        flpTickets.Dock = DockStyle.Fill;
        flpTickets.Location = new Point(10, 8);
        flpTickets.Size = new Size(980, 516);
        flpTickets.TabIndex = 0;
        flpTickets.Name = "flpTickets";
        flpTickets.SizeChanged += flpTickets_SizeChanged;
        // lblEmpty
        lblEmpty.BackColor = Color.WhiteSmoke;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEmpty.ForeColor = Color.FromArgb(82, 46, 24);
        lblEmpty.Size = new Size(980, 516);
        lblEmpty.Text = "Chưa có món cần xử lý";
        lblEmpty.Visible = false;
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Name = "lblEmpty";
        // KitchenForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(1000, 646);
        Controls.Add(pnlBody);
        Controls.Add(pnlToolbar);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(690, 420);
        Name = "KitchenForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bếp - Phiếu gọi món";
        Shown += KitchenForm_Shown;
        FormClosed += KitchenForm_FormClosed;
        pnlToolbar.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private Panel pnlToolbar;
    private Button btnAll;
    private Button btnPending;
    private Button btnCooking;
    private Button btnReady;
    private Panel pnlBody;
    private FlowLayoutPanel flpTickets;
    private Label lblEmpty;
}
