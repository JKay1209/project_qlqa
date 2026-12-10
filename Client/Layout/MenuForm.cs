using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Client.Layout
{
    public partial class MenuForm : Form
    {
        private static readonly Color ActiveCategoryBackColor = Color.FromArgb(122, 74, 42);
        private static readonly Color ActiveCategoryForeColor = Color.White;
        private static readonly Color InactiveCategoryBackColor = Color.FromArgb(230, 224, 218);
        private static readonly Color InactiveCategoryForeColor = Color.FromArgb(82, 46, 24);

        private const int MenuItemCount = 9;
        private const int MinPriceStep = 3;   // 15,000 đ
        private const int MaxPriceStep = 13;  // 65,000 đ
        private const decimal PriceStep = 5000m;

        private readonly Random _random = new Random();
        private decimal _totalPrice;

        private sealed class OrderedItem
        {
            public string Name { get; }
            public decimal UnitPrice { get; }

            public OrderedItem(string name, decimal unitPrice)
            {
                Name = name;
                UnitPrice = unitPrice;
            }

            public override string ToString()
            {
                return $"{Name} - {FormatPrice(UnitPrice)}";
            }
        }

        /// <summary>
        /// Tên bàn đang chọn món.
        /// </summary>
        public string TableName { get; private set; } = "Bàn 01";

        public MenuForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            AssignRandomPrices();
            UpdateTotalPriceLabel();
            SelectCategory(isFood: true);
        }

        public MenuForm(string tableName) : this()
        {
            SetTableName(tableName);
        }

        /// <summary>
        /// Cập nhật tên bàn hiển thị trên thanh tiêu đề của thực đơn.
        /// </summary>
        public void SetTableName(string tableName)
        {
            string normalized = string.IsNullOrWhiteSpace(tableName) ? "Bàn 01" : tableName.Trim();
            TableName = normalized;
            lblTitle.Text = $"THỰC ĐƠN - {normalized.ToUpper()}";
        }

        private void btnMonAn_Click(object sender, EventArgs e)
        {
            SelectCategory(isFood: true);
        }

        private void btnMonUong_Click(object sender, EventArgs e)
        {
            SelectCategory(isFood: false);
        }

        private void SelectCategory(bool isFood)
        {
            flpMonAn.Visible = isFood;
            flpMonUong.Visible = !isFood;

            btnMonAn.BackColor = isFood ? ActiveCategoryBackColor : InactiveCategoryBackColor;
            btnMonAn.ForeColor = isFood ? ActiveCategoryForeColor : InactiveCategoryForeColor;

            btnMonUong.BackColor = isFood ? InactiveCategoryBackColor : ActiveCategoryBackColor;
            btnMonUong.ForeColor = isFood ? InactiveCategoryForeColor : ActiveCategoryForeColor;
        }

        private void SelectFoodButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn) || btn.Parent == null)
            {
                return;
            }

            string index = btn.Tag?.ToString();
            Label lblName = FindChildLabel(btn.Parent, $"lblFoodName{index}")
                ?? FindChildLabel(btn.Parent, $"lblDrinkName{index}");
            Label lblPrice = FindChildLabel(btn.Parent, $"lblFoodPrice{index}")
                ?? FindChildLabel(btn.Parent, $"lblDrinkPrice{index}");

            string foodName = lblName != null ? lblName.Text.Trim() : $"Món {index}";
            string priceText = lblPrice != null ? lblPrice.Text.Trim() : "0 đ";
            decimal price = ParsePrice(priceText);

            lstOrderedItems.Items.Add(new OrderedItem(foodName, price));
            _totalPrice += price;
            UpdateTotalPriceLabel();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (lstOrderedItems.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn món cần xóa trong danh sách!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            RemoveSelectedOrderItem();
        }

        private void lstOrderedItems_DoubleClick(object sender, EventArgs e)
        {
            if (lstOrderedItems.SelectedIndex < 0)
            {
                return;
            }

            RemoveSelectedOrderItem();
        }

        private void RemoveSelectedOrderItem()
        {
            int selectedIndex = lstOrderedItems.SelectedIndex;
            if (selectedIndex < 0)
            {
                return;
            }

            object selectedItem = lstOrderedItems.Items[selectedIndex];
            decimal itemPrice = selectedItem is OrderedItem orderedItem
                ? orderedItem.UnitPrice
                : ParsePrice(selectedItem?.ToString());

            lstOrderedItems.Items.RemoveAt(selectedIndex);
            _totalPrice = Math.Max(0m, _totalPrice - itemPrice);
            UpdateTotalPriceLabel();
        }

        private void AssignRandomPrices()
        {
            for (int i = 1; i <= MenuItemCount; i++)
            {
                SetRandomPrice(flpMonAn, $"lblFoodPrice{i}");
                SetRandomPrice(flpMonUong, $"lblDrinkPrice{i}");
            }
        }

        private void SetRandomPrice(Control container, string labelName)
        {
            Control[] matches = container.Controls.Find(labelName, true);
            if (matches.Length > 0 && matches[0] is Label priceLabel)
            {
                decimal price = _random.Next(MinPriceStep, MaxPriceStep + 1) * PriceStep;
                priceLabel.Text = FormatPrice(price);
            }
        }

        private void UpdateTotalPriceLabel()
        {
            lblTotalPrice.Text = $"Tổng tiền: {FormatPrice(_totalPrice)}";
        }

        private static string FormatPrice(decimal price)
        {
            return $"{price.ToString("N0", CultureInfo.InvariantCulture)} đ";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (lstOrderedItems.Items.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn ít nhất một món trước khi xác nhận!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Đã xác nhận gọi {lstOrderedItems.Items.Count} món cho {TableName}.\n{lblTotalPrice.Text}",
                "Xác nhận thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private static Label FindChildLabel(Control parent, string name)
        {
            Control[] matches = parent.Controls.Find(name, false);
            return matches.Length > 0 ? matches[0] as Label : null;
        }

        private static decimal ParsePrice(string priceText)
        {
            if (string.IsNullOrWhiteSpace(priceText))
            {
                return 0m;
            }

            StringBuilder digits = new StringBuilder();
            foreach (char c in priceText)
            {
                if (char.IsDigit(c))
                {
                    digits.Append(c);
                }
            }

            return decimal.TryParse(digits.ToString(), out decimal value) ? value : 0m;
        }
    }
}
