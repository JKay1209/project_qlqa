using Client.LayoutLogics.Menu;
using Client.LayoutLogics.Payment;
using Client.Security;
using Shared.DTOs.Menu;
using Client.Helpers;
using Client.Layout.Payment;
using Client.LayoutLogics.Order;
using Shared.DTOs.Order;
using Shared.DTOs.Payment;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Client.Layout.Menu
{
    public partial class MenuForm : Form
    {
        private static readonly Color ActiveCategoryBackColor = Color.FromArgb(122, 74, 42);
        private static readonly Color ActiveCategoryForeColor = Color.White;
        private static readonly Color InactiveCategoryBackColor = Color.FromArgb(230, 224, 218);
        private static readonly Color InactiveCategoryForeColor = Color.FromArgb(82, 46, 24);

        private decimal _totalPrice;

        private readonly OrderLogic _orderLogic = new OrderLogic();
        private readonly MenuLogic _menu = new();
        private readonly int? _orderId;
        private bool _submitting;
        private sealed class OrderedItem
        {
            public string Name { get; }
            public decimal UnitPrice { get; }
            public int MenuItemId { get; }  

            public OrderedItem(string name, decimal unitPrice, int menuItemId)
            {
                Name = name;
                UnitPrice = unitPrice;
                MenuItemId = menuItemId;
            }

            public override string ToString() => $"{Name} - {FormatPrice(UnitPrice)}";
        }

        /// <summary>
        /// Tên bàn đang chọn món.
        /// </summary>
        public string TableName { get; private set; } = "Xem thực đơn";

        public MenuForm(int tableId = 0, string tableName = "Xem thực đơn", int? orderId = null)
        {
            InitializeComponent();
            DoubleBuffered = true;
            _orderId = orderId;
            _orderLogic.TableId = tableId;
            _orderLogic.ExpectedOrderId = orderId ?? 0;
            SetTableName(tableName);
            btnPay.Click += btnPay_Click;
            btnPay.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnPay.Enabled = orderId.HasValue && PaymentLogic.CanPay(SessionManager.Role);
            btnConfirm.Enabled = tableId > 0 && OrderLogic.CanSubmit;
            lblOrderedHeader.Text = btnConfirm.Enabled ? "Món chọn thêm" : "Chế độ xem";
            _menu.Start();
            _menu.Changed += OnMenuChanged;
            Shown += async (_, _) => await LoadMenuAsync();
            FormClosing += (_, e) => e.Cancel = _submitting;
            UpdateTotalPriceLabel();
            SelectCategory(isFood: true);

            _orderLogic.OrderRejected += OnOrderRejected;
            _orderLogic.PendingCountChanged += OnPendingCountChanged;
            _orderLogic.Start();

            FormClosed += (_, _) =>
            {
                _orderLogic.OrderRejected -= OnOrderRejected;
                _orderLogic.PendingCountChanged -= OnPendingCountChanged;
                _orderLogic.Dispose();
                _menu.Changed -= OnMenuChanged;
                _menu.Dispose();
            };
        }

        public void SetTableName(string tableName)
        {
            string normalized = string.IsNullOrWhiteSpace(tableName) ? "Bàn 01" : tableName.Trim();
            TableName = normalized;
            lblTitle.Text = $"THỰC ĐƠN - {normalized.ToUpper()}";
            Text = $"Thực đơn - {normalized}";
        }


        // Server báo order bị từ chối (món hết, sai quyền...)
        private void OnOrderRejected(CreateOrderRequest request, string reason)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(() => MessageBox.Show(
                $"Đơn hàng bị Server từ chối: {reason}",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning));
        }

        private void OnPendingCountChanged(int count)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(() => Text = count > 0
                ? $"Thực đơn - {TableName} (đang gửi {count} đơn...)"
                : $"Thực đơn - {TableName}");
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

        private void OnMenuChanged()
        {
            if (!IsDisposed && IsHandleCreated) BeginInvoke(async () =>
            {
                if (IsDisposed) return;
                if (lstOrderedItems.Items.Count > 0)
                {
                    _orderLogic.ClearCart();
                    lstOrderedItems.Items.Clear();
                    _totalPrice = 0;
                    UpdateTotalPriceLabel();
                    MessageBox.Show("Thực đơn đã thay đổi. Vui lòng chọn lại món theo giá mới.");
                }
                await LoadMenuAsync();
            });
        }

        private async Task LoadMenuAsync()
        {
            MenuDto? menu = null;
            string? error = null;
            try
            {
                if (SessionManager.Role == Shared.Enums.UserRole.Customer)
                    menu = await new Client.Services.CatalogService().LoadAsync();
                else
                    (_, menu, error) = await _menu.LoadAsync(onlyAvailable: true);
            }
            catch (Exception ex) { error = ex.Message; }
            if (IsDisposed) return;
            foreach (var panel in new[] { flpMonAn, flpMonUong })
                while (panel.Controls.Count > 0) panel.Controls[0].Dispose();
            if (menu is null)
            {
                var retry = new Button { Text = "Tải lại thực đơn", AutoSize = true };
                retry.Click += async (_, _) => await LoadMenuAsync();
                flpMonAn.Controls.Add(retry);
                SelectCategory(true);
                MessageBox.Show(error ?? "Không tải được thực đơn.");
                return;
            }
            var drinks = menu.Categories.Where(c => c.Name.Contains("uống", StringComparison.OrdinalIgnoreCase)
                || c.Name.Contains("nước", StringComparison.OrdinalIgnoreCase)).Select(c => c.Id).ToHashSet();
            foreach (var item in menu.Items)
                (drinks.Contains(item.CategoryId) ? flpMonUong : flpMonAn).Controls.Add(TaoTheMon(item));
            SelectCategory(flpMonAn.Controls.Count > 0);
        }

        private Panel TaoTheMon(MenuItemDto item)
        {
            string tenMon = item.Name;
            decimal gia = item.FinalPrice;
            string tenFileAnh = Path.GetFileName(item.ImageUrl ?? "");
            Panel pnlCard = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8),
                Size = new Size(164, 218)
            };

            PictureBox pic = new PictureBox
            {
                BackColor = Color.FromArgb(235, 235, 235),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(22, 12),
                Size = new Size(120, 90),
                SizeMode = PictureBoxSizeMode.Zoom,
                TabStop = false
            };

            Image? loadedImage = LoadMenuImage(tenFileAnh);
            if (loadedImage != null)
            {
                pic.Image = loadedImage;
                pic.Disposed += (_, _) => loadedImage.Dispose();
            }
            else
            {
                pic.Paint += (s, e) =>
                {
                    if (pic.Image != null)
                    {
                        return;
                    }

                    e.Graphics.Clear(Color.FromArgb(235, 235, 235));
                    using (Pen borderPen = new Pen(Color.FromArgb(200, 200, 200)))
                    {
                        e.Graphics.DrawRectangle(borderPen, 0, 0, pic.Width - 1, pic.Height - 1);
                    }

                    using (Font font = new Font("Segoe UI", 9F, FontStyle.Italic))
                    using (Brush brush = new SolidBrush(Color.FromArgb(120, 120, 120)))
                    using (StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        e.Graphics.DrawString(item.DiscountPercent > 0 ? $"-{item.DiscountPercent}%" : tenMon, font, brush, new RectangleF(0, 0, pic.Width, pic.Height), format);
                    }
                };
            }

            Label lblName = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(82, 46, 24),
                Location = new Point(8, 108),
                Size = new Size(146, 34),
                Text = tenMon,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblPrice = new Label
            {
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(122, 74, 42),
                Location = new Point(8, 144),
                Size = new Size(146, 22),
                Text = FormatPrice(gia),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnSelect = new Button
            {
                BackColor = Color.SeaGreen,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 172),
                Size = new Size(126, 32),
                Text = "Chọn",
                UseVisualStyleBackColor = false
            };
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.Enabled = btnConfirm.Enabled;
            btnSelect.Click += (s, e) => AddOrderedItem(item.Id, tenMon, gia);

            pnlCard.Controls.Add(pic);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(btnSelect);

            return pnlCard;
        }

        private static Image? LoadMenuImage(string tenFileAnh)
        {
            if (string.IsNullOrWhiteSpace(tenFileAnh))
            {
                return null;
            }

            string[] candidatePaths =
            {
                Path.Combine(Application.StartupPath, "MenuImages", tenFileAnh),
                Path.Combine(Directory.GetCurrentDirectory(), "MenuImages", tenFileAnh)
            };

            foreach (string path in candidatePaths)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                    using (Image img = Image.FromStream(stream))
                    {
                        return new Bitmap(img);
                    }
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }


        // Cộng dồn vào giỏ hiển thị đồng thời nạp vào giỏ thật của OrderLogic
        private void AddOrderedItem(int menuItemId, string itemName, decimal price)
        {
            lstOrderedItems.Items.Add(new OrderedItem(itemName, price, menuItemId));
            _orderLogic.AddOrUpdateItem(menuItemId, itemName, price, quantity: 1);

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


        // Xóa khỏi cả ListBox lẫn giỏ hàng OrderLogic
        private void RemoveSelectedOrderItem()
        {
            int selectedIndex = lstOrderedItems.SelectedIndex;
            if (selectedIndex < 0) 
                return;

            if (lstOrderedItems.Items[selectedIndex] is not OrderedItem orderedItem) return;
            int count = lstOrderedItems.Items.OfType<OrderedItem>().Count(i => i.MenuItemId == orderedItem.MenuItemId);
            _orderLogic.ChangeQuantity(orderedItem.MenuItemId, null, count - 1);
            _totalPrice -= orderedItem.UnitPrice;
            lstOrderedItems.Items.RemoveAt(selectedIndex);
            UpdateTotalPriceLabel();
        }

        private void lstOrderedItems_DoubleClick(object sender, EventArgs e)
        {
            if (lstOrderedItems.SelectedIndex < 0)
            {
                return;
            }

            RemoveSelectedOrderItem();
        }


        private void UpdateTotalPriceLabel()
        {
            lblTotalPrice.Text = $"Tổng tiền: {FormatPrice(_totalPrice)}";
        }

        private static string FormatPrice(decimal price)
        {
            return $"{price.ToString("N0", CultureInfo.InvariantCulture)} đ";
        }

        // Đơn mất mạng được giữ trong hàng đợi.
        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (lstOrderedItems.Items.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một món trước khi xác nhận!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _submitting = true;
            Enabled = false;
            Client.LayoutLogics.Order.SubmitOrderResult result;
            try
            {
                result = await _orderLogic.SubmitAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không gửi được món");
                return;
            }
            finally
            {
                _submitting = false;
                Enabled = true;
            }

            if (!result.Ok)
            {
                MessageBox.Show(result.Error ?? "Gửi đơn thất bại.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(result.Queued ? result.Error : $"Đã gửi món cho {TableName}.", "Gọi món");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            if (_orderId is not int orderId) return;
            if (lstOrderedItems.Items.Count != 0)
            {
                MessageBox.Show("Hãy gửi hoặc xóa các món đang chọn trước khi thanh toán.");
                return;
            }
            using var payment = new PaymentForm(orderId);
            if (payment.ShowDialog(this) != DialogResult.OK || payment.Result is not { } result) return;
            MessageBox.Show($"Đã thanh toán. Tiền thối {FormatPrice(result.Change)}");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
