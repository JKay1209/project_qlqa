using Client.LayoutLogics.Menu;
using Shared.DTOs.Menu;

namespace Client.Layout.Menu;

internal sealed class CatalogForm : Form
{
    private readonly MenuLogic _logic = new();
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
        AllowUserToAddRows = false, RowHeadersVisible = false, BackgroundColor = Color.White
    };
    private MenuDto? _menu;
    private List<PromotionDto> _promos = [];
    private readonly FlowLayoutPanel _bar = new() { Dock = DockStyle.Top, Height = 62, Padding = new Padding(10) };

    public CatalogForm()
    {
        Text = "Quản lý thực đơn và khuyến mãi";
        ClientSize = new Size(970, 555);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FloralWhite;
        Font = new Font("Segoe UI", 10);
        Controls.Add(_grid);
        Controls.Add(_bar);
        _type.Items.AddRange(["Món ăn", "Danh mục", "Khuyến mãi"]);
        _type.SelectedIndex = 0;
        _type.SelectedIndexChanged += (_, _) => Display();
        _bar.Controls.Add(_type);
        void Add(string text, Func<Task> action)
        {
            var b = new Button { Text = text, Width = 105, Height = 32 };
            b.Click += async (_, _) =>
            {
                _bar.Enabled = false;
                try { await action(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally { if (!IsDisposed) _bar.Enabled = true; }
            };
            _bar.Controls.Add(b);
        }
        Add("Tải lại", Reload);
        Add("Thêm", () => Edit(true));
        Add("Sửa", () => Edit(false));
        Add("Xóa", Delete);
        Shown += async (_, _) => { _logic.Start(); await Reload(); };
        FormClosed += (_, _) => _logic.Dispose();
    }

    private async Task Reload()
    {
        var menu = await _logic.LoadAsync();
        var promos = await _logic.LoadPromotionsAsync();
        if (IsDisposed) return;
        if (!menu.Ok || !promos.Ok) { MessageBox.Show(menu.Error ?? promos.Error); return; }
        _menu = menu.Data;
        _promos = promos.Data ?? [];
        Display();
    }

    private void Display()
    {
        if (_menu == null) return;
        _grid.DataSource = _type.SelectedIndex switch { 0 => _menu.Items, 1 => _menu.Categories, _ => _promos };
        foreach (DataGridViewColumn column in _grid.Columns)
            column.HeaderText = column.Name switch
            {
                "Name" => "Tên", "Price" => "Giá gốc", "FinalPrice" => "Giá bán", "Available" => "Còn bán",
                "DiscountPercent" => "Giảm (%)", "CategoryId" => "Mã nhóm", "MenuItemId" => "Mã món",
                "StartDate" => "Bắt đầu (UTC)", "EndDate" => "Kết thúc (UTC)", "TargetName" => "Áp dụng",
                "IsActive" => "Bật", "Description" => "Mô tả", "ImageUrl" => "Ảnh", _ => column.Name
            };
    }

    private async Task Finish((bool Ok, string? Error) result)
    {
        if (!result.Ok) MessageBox.Show(result.Error);
        else if (!IsDisposed) await Reload();
    }

    private async Task Delete()
    {
        var row = _grid.CurrentRow?.DataBoundItem;
        if (row == null || MessageBox.Show("Xóa mục đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        await Finish(await (row switch
        {
            MenuItemDto m => _logic.DeleteItemAsync(m.Id),
            CategoryDto c => _logic.DeleteCategoryAsync(c.Id),
            PromotionDto p => _logic.DeletePromotionAsync(p.Id),
            _ => throw new InvalidOperationException()
        }));
    }

    private async Task Edit(bool create)
    {
        if (_menu == null) return;
        var row = create ? null : _grid.CurrentRow?.DataBoundItem;
        if (!create && row == null) return;
        var m = row as MenuItemDto;
        var c = row as CategoryDto;
        var p = row as PromotionDto;
        using var form = new Form { Text = (create ? "Thêm " : "Sửa ") + _type.Text, StartPosition = FormStartPosition.CenterParent, Font = Font };
        int y = 18;
        void Field(string label, Control control)
        {
            form.Controls.Add(new Label { Left = 15, Top = y + 4, Text = label, Width = 142 });
            control.SetBounds(158, y, 285, 30);
            form.Controls.Add(control);
            y += 42;
        }
        var name = new TextBox { Text = m?.Name ?? c?.Name ?? p?.Name ?? "" };
        Field("Tên", name);
        var amount = new NumericUpDown { Maximum = 1000000000, ThousandsSeparator = true, Value = m?.Price ?? p?.DiscountPercent ?? 10 };
        var active = new CheckBox { Checked = m?.Available ?? p?.IsActive ?? true };
        var start = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Value = p?.StartDate.ToLocalTime() ?? DateTime.Now };
        var end = new DateTimePicker { Format = start.Format, CustomFormat = start.CustomFormat, Value = p?.EndDate.ToLocalTime() ?? DateTime.Now.AddDays(7) };
        var scope = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        var options = new List<(string Title, int? Category, int? Item)>();
        if (_type.SelectedIndex == 2) options.Add(("Tất cả", null, null));
        foreach (var cat in _menu.Categories) options.Add(("Nhóm • " + cat.Name, cat.Id, null));
        if (_type.SelectedIndex == 2)
            foreach (var item in _menu.Items) options.Add(("Món • " + item.Name, null, item.Id));
        if (_type.SelectedIndex != 1)
        {
            if (options.Count == 0) { MessageBox.Show("Hãy tạo danh mục trước."); return; }
            scope.Items.AddRange(options.Select(o => o.Title).ToArray());
            scope.SelectedIndex = Math.Max(0, options.FindIndex(o => o.Category == (m?.CategoryId ?? p?.CategoryId) && o.Item == p?.MenuItemId));
            Field("Áp dụng", scope);
            Field(_type.SelectedIndex == 0 ? "Giá bán (đ)" : "Giảm (%)", amount);
            Field("Đang hoạt động", active);
            if (_type.SelectedIndex == 2) { Field("Bắt đầu", start); Field("Kết thúc", end); }
        }
        var save = new Button { Text = "Lưu", DialogResult = DialogResult.OK, Left = 310, Top = y, Width = 132, Height = 36 };
        form.AcceptButton = save;
        form.Controls.Add(save);
        form.ClientSize = new Size(468, y + 56);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        string title = name.Text.Trim();
        if (_type.SelectedIndex == 1)
        {
            await Finish(await (create ? _logic.AddCategoryAsync(title) : _logic.UpdateCategoryAsync(c!.Id, title)));
            return;
        }
        var target = options[scope.SelectedIndex];
        if (_type.SelectedIndex == 0)
        {
            var request = new SaveMenuItemRequest(m?.Id ?? 0, target.Category!.Value, title, amount.Value, active.Checked, m?.Description, m?.ImageUrl);
            await Finish(await (create ? _logic.AddItemAsync(request) : _logic.UpdateItemAsync(request)));
        }
        else
        {
            var request = new PromotionDto(p?.Id ?? 0, title, (int)amount.Value, start.Value.ToUniversalTime(), end.Value.ToUniversalTime(),
                active.Checked, target.Category, target.Item);
            await Finish(await (create ? _logic.AddPromotionAsync(request) : _logic.UpdatePromotionAsync(request)));
        }
    }
}
