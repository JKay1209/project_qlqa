using Shared.Constants;
using Shared.DTOs.Menu;
using Client.LayoutLogics.Menu;

namespace Client.Layout.Menu;

internal partial class CatalogEditForm : Form
{
    private sealed record Scope(string Title, int? Category, int? Item);
    private readonly List<Scope> _options = [];
    private readonly MenuLogic? _logic;
    private readonly CatalogSection _section;
    private readonly object? _row;
    private bool _saving;

    public string EntryName => txtName.Text.Trim();
    public decimal Amount => numAmount.Value;
    public bool Active => chkActive.Checked;
    public DateTime StartUtc => dtStart.Value.ToUniversalTime();
    public DateTime EndUtc => dtEnd.Value.ToUniversalTime();
    public (int? Category, int? Item) Target
    {
        get
        {
            var scope = _options[cboScope.SelectedIndex];
            return (scope.Category, scope.Item);
        }
    }

    public CatalogEditForm()
    {
        InitializeComponent();
    }

    public CatalogEditForm(MenuLogic logic, CatalogSection section, MenuDto menu, object? row) : this()
    {
        _logic = logic;
        _section = section;
        _row = row;
        var item = row as MenuItemDto;
        var category = row as CategoryDto;
        var promo = row as PromotionDto;
        string subject = section switch
        {
            CatalogSection.Categories => "danh mục",
            CatalogSection.Promotions => "khuyến mãi",
            _ => "món ăn"
        };
        Text = (row == null ? "Thêm " : "Sửa ") + subject;
        lblTitle.Text = Text.ToUpper();
        txtName.Text = item?.Name ?? category?.Name ?? promo?.Name ?? "";
        txtName.MaxLength = MenuLimits.MaxNameLength;

        bool isPromo = section == CatalogSection.Promotions;
        bool isCategory = section == CatalogSection.Categories;
        lblStart.Visible = dtStart.Visible = lblEnd.Visible = dtEnd.Visible = isPromo;
        lblScope.Visible = cboScope.Visible = lblAmount.Visible = numAmount.Visible = !isCategory;
        lblStatus.Visible = chkActive.Visible = !isCategory;
        if (!isPromo)
            ClientSize = new Size(ClientSize.Width, (isCategory ? lblScope.Top : lblStart.Top) + pnlActions.Height);
        if (isCategory) return;

        if (isPromo)
        {
            _options.Add(new Scope("Tất cả", null, null));
            dtStart.Value = promo?.StartDate.ToLocalTime() ?? DateTime.Now;
            dtEnd.Value = promo?.EndDate.ToLocalTime() ?? DateTime.Now.AddDays(7);
        }
        else
        {
            lblScope.Text = "Danh mục";
            lblAmount.Text = "Giá gốc (đ)";
            chkActive.Text = "Còn bán";
        }

        foreach (var c in menu.Categories)
            _options.Add(new Scope(isPromo ? "Nhóm • " + c.Name : c.Name, c.Id, null));
        if (isPromo)
            foreach (var m in menu.Items)
                _options.Add(new Scope("Món • " + m.Name, null, m.Id));

        cboScope.Items.AddRange(_options.Select(o => o.Title).ToArray());
        cboScope.SelectedIndex = Math.Max(0, _options.FindIndex(o =>
            o.Category == (item?.CategoryId ?? promo?.CategoryId) && o.Item == promo?.MenuItemId));
        numAmount.Maximum = isPromo ? MenuLimits.MaxDiscountPercent : MenuLimits.MaxPrice;
        numAmount.Minimum = isPromo ? MenuLimits.MinDiscountPercent : 0;
        numAmount.Value = item?.Price ?? promo?.DiscountPercent ?? 10;
        chkActive.Checked = item?.Available ?? promo?.IsActive ?? true;
    }

    private void CatalogEditForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_saving && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_saving || _logic == null) return;
        _saving = true;
        Enabled = false;
        try
        {
            var result = await SaveAsync(_logic);
            if (IsDisposed) return;
            if (result.Ok) DialogResult = DialogResult.OK;
            else MessageBox.Show(this, result.Error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, Text);
        }
        finally
        {
            _saving = false;
            if (!IsDisposed) Enabled = true;
        }
    }

    private Task<(bool Ok, string? Error)> SaveAsync(MenuLogic logic)
    {
        if (_section == CatalogSection.Categories)
            return _row is CategoryDto category
                ? logic.UpdateCategoryAsync(category.Id, EntryName)
                : logic.AddCategoryAsync(EntryName);

        var target = Target;
        if (_section == CatalogSection.Items)
        {
            var item = _row as MenuItemDto;
            var request = new SaveMenuItemRequest(item?.Id ?? 0, target.Category!.Value, EntryName,
                Amount, Active, item?.Description, item?.ImageUrl);
            return item == null ? logic.AddItemAsync(request) : logic.UpdateItemAsync(request);
        }

        var promo = _row as PromotionDto;
        var promotion = new PromotionDto(promo?.Id ?? 0, EntryName, (int)Amount, StartUtc, EndUtc,
            Active, target.Category, target.Item);
        return promo == null ? logic.AddPromotionAsync(promotion) : logic.UpdatePromotionAsync(promotion);
    }
}
