using Client.LayoutLogics.Menu;
using Shared.DTOs.Menu;
using System.Globalization;

namespace Client.Layout.Menu;

internal sealed partial class CatalogForm : Form
{
    private readonly MenuLogic _logic = new();
    private MenuDto? _menu;
    private List<PromotionDto> _promos = [];
    private CatalogSection _section;

    private SynchronizationContext? _ui;
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 150 };
    private bool _busy;
    private bool _refreshPending;

    public CatalogForm()
    {
        InitializeComponent();
    }

    private async void CatalogForm_Shown(object? sender, EventArgs e)
    {
        _ui = SynchronizationContext.Current;
        _refreshTimer.Tick += RefreshTimer_Tick;
        _logic.Changed += OnMenuChanged;
        _logic.Start(refreshOnConnect: true);
        grid.Visible = false;
        lblEmpty.Visible = true;
        await RunAsync(Reload);
    }

    private void CatalogForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _ui = null;
        _refreshTimer.Dispose();
        _logic.Changed -= OnMenuChanged;
        _logic.Dispose();
    }

    private void btnItems_Click(object? sender, EventArgs e) => Display(CatalogSection.Items);
    private void btnCategories_Click(object? sender, EventArgs e) => Display(CatalogSection.Categories);
    private void btnPromotions_Click(object? sender, EventArgs e) => Display(CatalogSection.Promotions);
    private async void btnReload_Click(object? sender, EventArgs e) => await RunAsync(Reload);
    private void btnAdd_Click(object? sender, EventArgs e) => Edit(true);
    private void btnEdit_Click(object? sender, EventArgs e) => Edit(false);
    private async void btnDelete_Click(object? sender, EventArgs e) => await RunAsync(Delete);
    private void grid_SelectionChanged(object? sender, EventArgs e) => UpdateActions();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && btnEdit.Enabled) Edit(false);
    }

    private void grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is DateTime date) e.Value = date.ToLocalTime();
    }

    private void OnMenuChanged() => _ui?.Post(_ => RequestReload(), null);

    // ACK và MENU_CHANGED có thể đến sát nhau. Chờ đóng hộp thoại trước khi đổi dữ liệu.
    private void RequestReload()
    {
        if (_ui == null) return;
        _refreshPending = true;
        if (!_busy) _refreshTimer.Start();
    }

    private async void RefreshTimer_Tick(object? sender, EventArgs e)
    {
        _refreshTimer.Stop();
        if (_refreshPending) await RunAsync(Reload);
    }

    private void UpdateActions()
    {
        btnAdd.Enabled = MenuLogic.CanManage && _menu != null;
        bool canEdit = btnAdd.Enabled && grid.CurrentRow != null;
        btnEdit.Enabled = btnDelete.Enabled = canEdit;
        btnEdit.BackColor = canEdit ? MenuStyle.Brown : Color.WhiteSmoke;
        btnDelete.BackColor = canEdit ? Color.FromArgb(245, 183, 177) : Color.WhiteSmoke;
    }

    private async Task RunAsync(Func<Task> action)
    {
        if (_busy || _ui == null) return;
        _busy = true;
        pnlToolbar.Enabled = false;
        try { await action(); }
        catch (Exception ex) { if (_ui != null) MessageBox.Show(this, ex.Message); }
        finally
        {
            _busy = false;
            if (_ui != null)
            {
                pnlToolbar.Enabled = true;
                UpdateActions();
                if (_menu == null) lblEmpty.Text = "Không tải được dữ liệu. Nhấn Tải lại để thử lại.";
                if (_refreshPending) _refreshTimer.Start();
            }
        }
    }

    private async Task Reload()
    {
        _refreshTimer.Stop();
        _refreshPending = false;
        var menu = await _logic.LoadAsync();
        if (_ui == null) return;
        if (!menu.Ok) { MessageBox.Show(this, menu.Error); return; }
        var promos = await _logic.LoadPromotionsAsync();
        if (_ui == null) return;
        if (!promos.Ok) { MessageBox.Show(this, promos.Error); return; }
        var selectedId = grid.CurrentRow?.Cells["Id"].Value;
        _menu = menu.Data;
        _promos = promos.Data ?? [];
        Display(_section);
        if (selectedId != null)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!Equals(row.Cells["Id"].Value, selectedId)) continue;
                grid.CurrentCell = row.Cells["Name"];
                break;
            }
        }
    }

    private void Display(CatalogSection section)
    {
        _section = section;
        var selected = section switch
        {
            CatalogSection.Items => btnItems,
            CatalogSection.Categories => btnCategories,
            _ => btnPromotions
        };
        MenuStyle.SelectButton(selected, btnItems, btnCategories, btnPromotions);
        if (_menu == null) return;

        grid.DataSource = section switch
        {
            CatalogSection.Items => _menu.Items,
            CatalogSection.Categories => _menu.Categories,
            _ => _promos
        };
        foreach (DataGridViewColumn column in grid.Columns)
        {
            var (title, width) = column.Name switch
            {
                "Id" => ("Mã", 54),
                "Name" => ("Tên " + (section == CatalogSection.Items ? "món" : selected.Text.ToLower()), 164),
                "Price" => ("Giá gốc", 105),
                "FinalPrice" => ("Giá bán", 105),
                "Available" => ("Còn bán", 82),
                "DiscountPercent" => ("Giảm (%)", 86),
                "CategoryId" => ("Mã nhóm", 86),
                "MenuItemId" => ("Mã món", 78),
                "StartDate" => ("Bắt đầu", 144),
                "EndDate" => ("Kết thúc", 144),
                "TargetName" => ("Áp dụng", 134),
                "IsActive" => ("Bật", 54),
                "Description" => ("Mô tả", 88),
                "ImageUrl" => ("Ảnh", 80),
                _ => (column.Name, 80)
            };
            column.HeaderText = title;
            column.MinimumWidth = LogicalToDeviceUnits(width);
            column.FillWeight = width;
            if (column.Name is "Price" or "FinalPrice")
            {
                column.DefaultCellStyle.Format = "#,0' đ'";
                column.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else if (column.Name is "StartDate" or "EndDate")
                column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            else if (column.Name is "Id" or "CategoryId" or "MenuItemId" or "DiscountPercent" or "Available" or "IsActive")
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        if (section == CatalogSection.Items)
        {
            grid.Columns["Name"]!.DisplayIndex = 1;
            grid.Columns["DiscountPercent"]!.DisplayIndex = 4;
            grid.Columns["FinalPrice"]!.DisplayIndex = 5;
        }
        if (section == CatalogSection.Categories)
            grid.Columns["Id"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

        lblEmpty.Text = $"Chưa có {selected.Text.ToLower()}. Nhấn Thêm để tạo mới.";
        grid.Visible = grid.Rows.Count > 0;
        lblEmpty.Visible = grid.Rows.Count == 0;
        UpdateActions();
    }

    private async Task Delete()
    {
        var row = grid.CurrentRow?.DataBoundItem;
        if (row == null || !MenuLogic.CanManage) return;
        string name = grid.CurrentRow!.Cells["Name"].Value?.ToString() ?? "";
        if (MessageBox.Show(this, $"Xóa “{name}”?", "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        var result = await (row switch
        {
            MenuItemDto m => _logic.DeleteItemAsync(m.Id),
            CategoryDto c => _logic.DeleteCategoryAsync(c.Id),
            PromotionDto p => _logic.DeletePromotionAsync(p.Id),
            _ => throw new InvalidOperationException()
        });
        if (_ui == null) return;
        if (result.Ok) RequestReload();
        else MessageBox.Show(this, result.Error);
    }

    private void Edit(bool create)
    {
        if (_busy || _menu == null || !MenuLogic.CanManage) return;
        var row = create ? null : grid.CurrentRow?.DataBoundItem;
        if (!create && row == null) return;
        if (_section == CatalogSection.Items && _menu.Categories.Count == 0)
        {
            MessageBox.Show(this, "Hãy tạo danh mục trước.");
            return;
        }

        _busy = true;
        try
        {
            using var form = new CatalogEditForm(_logic, _section, _menu, row);
            if (form.ShowDialog(this) == DialogResult.OK) RequestReload();
        }
        finally
        {
            _busy = false;
            if (_refreshPending && _ui != null) _refreshTimer.Start();
        }
    }
}

internal enum CatalogSection { Items, Categories, Promotions }
