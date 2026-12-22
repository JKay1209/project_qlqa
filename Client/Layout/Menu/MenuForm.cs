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
            LoadSampleMenu();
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
            Text = $"Thực đơn - {normalized}";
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

        private void LoadSampleMenu()
        {
            flpMonAn.Controls.Clear();
            flpMonAn.Controls.Add(TaoTheMon("Chân gà sả tắc", 65000, "chan_ga_sa_tac.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Đậu hũ chiên giòn mắm hành", 45000, "dau_hu_mam_hanh.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Khoai tây chiên bơ tỏi", 45000, "khoai_tay_bo_toi.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Khô mực nướng muối ớt", 95000, "kho_muc_nuong.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Gỏi xoài khô cá sặc", 75000, "goi_xoai_ca_sac.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Gỏi bò bóp thấu", 95000, "goi_bo_bop_thau.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Gỏi ngó sen tôm thịt", 85000, "goi_ngo_sen.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Ếch xào sả ớt", 85000, "ech_xao_sa_ot.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Ếch chiên nước mắm", 85000, "ech_chien_mam.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Bò lúc lắc khoai tây", 125000, "bo_luc_lac.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Bò né thiên lý", 115000, "bo_ne_thien_ly.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Sụn gà rang muối Hồng Kông", 80000, "sun_ga_rang_muoi.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Dồi sụn nướng mật ong", 75000, "doi_sun_nuong.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Ba rọi nướng riềng mẻ", 95000, "ba_roi_rieng_me.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Bạch tuộc nướng sa tế", 110000, "bach_tuoc_nuong.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Tôm sú nướng muối ớt", 135000, "tom_nuong_muoi_ot.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Nghêu hấp sả ớt", 65000, "ngheu_hap_sa.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Sò huyết rang me", 85000, "so_huyet_rang_me.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Lẩu Thái hải sản chua cay", 220000, "lau_thai_hai_san.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Lẩu gà lá é", 200000, "lau_ga_la_e.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Lẩu bò nhúng dấm", 240000, "lau_bo_nhung_dam.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Cơm chiên hải sản", 75000, "com_chien_hai_san.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Cơm chiên cá mặn gà xé", 70000, "com_chien_ca_man.jpg"));
            flpMonAn.Controls.Add(TaoTheMon("Mỳ xào bò rau cải", 65000, "my_xao_bo.jpg"));

            flpMonUong.Controls.Clear();
            flpMonUong.Controls.Add(TaoTheMon("Bia Tiger Bạc (Lon)", 22000, "bia_tiger_bac.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Tiger Nâu (Lon)", 20000, "bia_tiger_nau.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Heineken Silver (Lon)", 25000, "bia_heineken_silver.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Heineken Nguyên Bản (Lon)", 25000, "bia_heineken.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Sài Gòn Special (Lon)", 18000, "bia_saigon_special.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Sài Gòn Chill (Lon)", 19000, "bia_saigon_chill.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia 333 (Lon)", 16000, "bia_333.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Larue (Lon)", 15000, "bia_larue.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Budweiser (Lon)", 26000, "bia_budweiser.png"));
            flpMonUong.Controls.Add(TaoTheMon("Bia Corona Extra (Chai)", 38000, "bia_corona.png"));
            flpMonUong.Controls.Add(TaoTheMon("Strongbow Táo / Dâu (Chai)", 28000, "strongbow.png"));
            flpMonUong.Controls.Add(TaoTheMon("Rượu Soju Hàn Quốc (Chai)", 65000, "ruou_soju.png"));
            flpMonUong.Controls.Add(TaoTheMon("Coca-Cola (Lon)", 15000, "cocacola.png"));
            flpMonUong.Controls.Add(TaoTheMon("Pepsi (Lon)", 15000, "pepsi.png"));
            flpMonUong.Controls.Add(TaoTheMon("7Up (Lon)", 15000, "7up.png"));
            flpMonUong.Controls.Add(TaoTheMon("Nước suối Aquafina / Lavie", 10000, "nuoc_suoi.png"));
        }

        /// <summary>
        /// Tạo nhanh một thẻ món ăn/đồ uống gồm ảnh (120x90), tên món, giá tiền và nút Chọn.
        /// </summary>
        private Panel TaoTheMon(string tenMon, int gia, string tenFileAnh)
        {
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

            Image loadedImage = LoadMenuImage(tenFileAnh);
            if (loadedImage != null)
            {
                pic.Image = loadedImage;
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
                        e.Graphics.DrawString("Ảnh mẫu", font, brush, new RectangleF(0, 0, pic.Width, pic.Height), format);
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
            btnSelect.Click += (s, e) => AddOrderedItem(tenMon, gia);

            pnlCard.Controls.Add(pic);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(btnSelect);

            return pnlCard;
        }

        private static Image LoadMenuImage(string tenFileAnh)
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

        private void AddOrderedItem(string itemName, decimal price)
        {
            lstOrderedItems.Items.Add(new OrderedItem(itemName, price));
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

            int diemCongThem = (int)(_totalPrice / 10000m);
            string email = MainForm.EmailHienTai;

            if (!string.IsNullOrWhiteSpace(email))
            {
                int diemHienCo = MainForm.DanhSachDiemKhach.TryGetValue(email, out int currentPts) ? currentPts : 0;
                int tongDiemMoi = diemHienCo + diemCongThem;
                MainForm.DanhSachDiemKhach[email] = tongDiemMoi;

                MessageBox.Show(
                    $"Thanh toán thành công {lstOrderedItems.Items.Count} món cho {TableName}.\n" +
                    $"{lblTotalPrice.Text}\n\n" +
                    $"Email tích điểm: {email}\n" +
                    $"Số điểm vừa cộng thêm: +{diemCongThem} điểm\n" +
                    $"Tổng điểm tích lũy mới: {tongDiemMoi} điểm",
                    "Thanh toán thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"Thanh toán thành công {lstOrderedItems.Items.Count} món cho {TableName}.\n{lblTotalPrice.Text}",
                    "Thanh toán thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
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

        private void flpMonAn_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
