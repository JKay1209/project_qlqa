namespace Client.Layout.Menu;

partial class CatalogForm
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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle alternateStyle = new DataGridViewCellStyle();
        lblTitle = new Label();
        pnlToolbar = new Panel();
        btnItems = new Button();
        btnCategories = new Button();
        btnPromotions = new Button();
        btnReload = new Button();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        pnlBody = new Panel();
        grid = new DataGridView();
        lblEmpty = new Label();
        pnlToolbar.SuspendLayout();
        pnlBody.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // lblTitle
        lblTitle.BackColor = Color.FromArgb(122, 74, 42);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Size = new Size(1000, 60);
        lblTitle.Text = "QUẢN LÝ THỰC ĐƠN VÀ KHUYẾN MÃI";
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
        pnlToolbar.Controls.Add(btnItems);
        pnlToolbar.Controls.Add(btnCategories);
        pnlToolbar.Controls.Add(btnPromotions);
        pnlToolbar.Controls.Add(btnReload);
        pnlToolbar.Controls.Add(btnAdd);
        pnlToolbar.Controls.Add(btnEdit);
        pnlToolbar.Controls.Add(btnDelete);
        // btnItems
        btnItems.BackColor = Color.FromArgb(122, 74, 42);
        btnItems.Cursor = Cursors.Hand;
        btnItems.FlatAppearance.BorderSize = 0;
        btnItems.FlatStyle = FlatStyle.Flat;
        btnItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnItems.ForeColor = Color.White;
        btnItems.Location = new Point(18, 8);
        btnItems.Size = new Size(126, 36);
        btnItems.TabIndex = 0;
        btnItems.Text = "Món ăn";
        btnItems.UseVisualStyleBackColor = false;
        btnItems.Click += btnItems_Click;
        btnItems.Name = "btnItems";
        // btnCategories
        btnCategories.BackColor = Color.FromArgb(230, 224, 218);
        btnCategories.Cursor = Cursors.Hand;
        btnCategories.FlatAppearance.BorderSize = 0;
        btnCategories.FlatStyle = FlatStyle.Flat;
        btnCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCategories.ForeColor = Color.FromArgb(82, 46, 24);
        btnCategories.Location = new Point(152, 8);
        btnCategories.Size = new Size(126, 36);
        btnCategories.TabIndex = 1;
        btnCategories.Text = "Danh mục";
        btnCategories.UseVisualStyleBackColor = false;
        btnCategories.Click += btnCategories_Click;
        btnCategories.Name = "btnCategories";
        // btnPromotions
        btnPromotions.BackColor = Color.FromArgb(230, 224, 218);
        btnPromotions.Cursor = Cursors.Hand;
        btnPromotions.FlatAppearance.BorderSize = 0;
        btnPromotions.FlatStyle = FlatStyle.Flat;
        btnPromotions.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPromotions.ForeColor = Color.FromArgb(82, 46, 24);
        btnPromotions.Location = new Point(286, 8);
        btnPromotions.Size = new Size(126, 36);
        btnPromotions.TabIndex = 2;
        btnPromotions.Text = "Khuyến mãi";
        btnPromotions.UseVisualStyleBackColor = false;
        btnPromotions.Click += btnPromotions_Click;
        btnPromotions.Name = "btnPromotions";
        // btnReload
        btnReload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReload.BackColor = Color.FromArgb(230, 224, 218);
        btnReload.Cursor = Cursors.Hand;
        btnReload.FlatAppearance.BorderSize = 0;
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReload.ForeColor = Color.FromArgb(82, 46, 24);
        btnReload.Location = new Point(606, 8);
        btnReload.Size = new Size(88, 36);
        btnReload.TabIndex = 3;
        btnReload.Text = "Tải lại";
        btnReload.UseVisualStyleBackColor = false;
        btnReload.Click += btnReload_Click;
        btnReload.Name = "btnReload";
        // btnAdd
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.BackColor = Color.SeaGreen;
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(702, 8);
        btnAdd.Size = new Size(88, 36);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Thêm";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        btnAdd.Name = "btnAdd";
        // btnEdit
        btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEdit.BackColor = Color.FromArgb(122, 74, 42);
        btnEdit.Cursor = Cursors.Hand;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(798, 8);
        btnEdit.Size = new Size(88, 36);
        btnEdit.TabIndex = 5;
        btnEdit.Text = "Sửa";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        btnEdit.Name = "btnEdit";
        // btnDelete
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(245, 183, 177);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.FromArgb(120, 40, 31);
        btnDelete.Location = new Point(894, 8);
        btnDelete.Size = new Size(88, 36);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        btnDelete.Name = "btnDelete";
        // pnlBody
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 114);
        pnlBody.Padding = new Padding(18, 16, 18, 18);
        pnlBody.Size = new Size(1000, 486);
        pnlBody.TabIndex = 1;
        pnlBody.Name = "pnlBody";
        pnlBody.Controls.Add(lblEmpty);
        pnlBody.Controls.Add(grid);
        // headerStyle
        headerStyle.BackColor = Color.FromArgb(230, 224, 218);
        headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        headerStyle.ForeColor = Color.FromArgb(82, 46, 24);
        headerStyle.SelectionBackColor = Color.FromArgb(230, 224, 218);
        headerStyle.SelectionForeColor = Color.FromArgb(82, 46, 24);
        headerStyle.WrapMode = DataGridViewTriState.False;
        // cellStyle
        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(82, 46, 24);
        cellStyle.SelectionBackColor = Color.FromArgb(122, 74, 42);
        cellStyle.SelectionForeColor = Color.White;
        cellStyle.Padding = new Padding(4, 0, 4, 0);
        // alternateStyle
        alternateStyle.BackColor = Color.FromArgb(250, 248, 246);
        // grid
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AlternatingRowsDefaultCellStyle = alternateStyle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle = headerStyle;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.DefaultCellStyle = cellStyle;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(230, 224, 218);
        grid.Location = new Point(18, 16);
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 38;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(964, 452);
        grid.TabIndex = 0;
        grid.Name = "grid";
        grid.SelectionChanged += grid_SelectionChanged;
        grid.CellFormatting += grid_CellFormatting;
        grid.CellDoubleClick += grid_CellDoubleClick;
        // lblEmpty
        lblEmpty.BackColor = Color.White;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEmpty.ForeColor = Color.FromArgb(82, 46, 24);
        lblEmpty.Size = new Size(964, 452);
        lblEmpty.Text = "Đang tải thực đơn…";
        lblEmpty.Visible = false;
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Name = "lblEmpty";
        // CatalogForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(1000, 600);
        Controls.Add(pnlBody);
        Controls.Add(pnlToolbar);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(864, 420);
        Name = "CatalogForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý thực đơn và khuyến mãi";
        Shown += CatalogForm_Shown;
        FormClosed += CatalogForm_FormClosed;
        pnlToolbar.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private Panel pnlToolbar;
    private Button btnItems;
    private Button btnCategories;
    private Button btnPromotions;
    private Button btnReload;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Panel pnlBody;
    private DataGridView grid;
    private Label lblEmpty;
}
