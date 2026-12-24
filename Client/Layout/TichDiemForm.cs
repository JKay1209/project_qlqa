using Shared.DTOs.Payment;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Client.Layout
{
    public partial class TichDiemForm : Form
    {
        private readonly Client.Services.PaymentService _service = new();
        private readonly TextBox _phone = new() { PlaceholderText = "Số điện thoại khách", MaxLength = 12, Width = 150, Location = new Point(20, 36) };

        public TichDiemForm()
        {
            InitializeComponent();
            lblEmailKhach.Visible = false;
            var lookup = new Button { Text = "Tra cứu", Location = new Point(178, 35), Size = new Size(94, 28) };
            pnlHeader.Controls.AddRange([_phone, lookup]);
            _phone.TextChanged += (_, _) => lblDiemHienTai.Text = "Chưa tra cứu";
            lookup.Click += async (_, _) => await UpdateBalanceAsync(null);
        }

        private void TichDiemForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Rewards.Catalog.Length; i++)
            {
                var gift = Rewards.Catalog[i];
                flpQuaDoiDiem.Controls.Add(TaoTheDoiDiem(i, gift.Name, gift.Cost, gift.Image));
            }
        }

        private async Task UpdateBalanceAsync(int? rewardId)
        {
            string phone = _phone.Text.Trim();
            if (!Rewards.ValidPhone(phone)) { MessageBox.Show("Nhập 9–12 chữ số."); return; }
            if (rewardId is int id && MessageBox.Show($"Đổi {Rewards.Catalog[id].Name} cho {phone}?",
                "Xác nhận đổi quà", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Enabled = false;
            try
            {
                var balance = rewardId is int gift
                    ? await _service.RedeemAsync(new(phone, gift, Guid.NewGuid()))
                    : await _service.BalanceAsync(phone);
                lblDiemHienTai.Text = $"{balance.Points:N0} điểm";
                if (rewardId.HasValue) MessageBox.Show("Đã đổi quà thành công.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message + " Vui lòng tra cứu lại trước khi đổi tiếp."); }
            finally { if (!IsDisposed) Enabled = true; }
        }

        private Panel TaoTheDoiDiem(int rewardId, string tenMon, int diemCanDoi, string tenFileAnh)
        {
            var card = new Panel
            {
                Size = new Size(255, 290),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            var picAnh = new PictureBox
            {
                Size = new Size(231, 145),
                Location = new Point(11, 11),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 240, 234)
            };

            string duongDanAnh = Path.Combine(Application.StartupPath, "MenuImages", tenFileAnh);
            if (File.Exists(duongDanAnh))
            {
                using var fs = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read);
                using var source = Image.FromStream(fs);
                picAnh.Image = new Bitmap(source);
                picAnh.Disposed += (_, _) => picAnh.Image?.Dispose();
            }

            var lblTenMon = new Label
            {
                Text = tenMon,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 42, 28),
                Location = new Point(11, 164),
                Size = new Size(231, 44),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblDiemCan = new Label
            {
                Text = $"{diemCanDoi} điểm",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(184, 92, 56),
                Location = new Point(11, 210),
                Size = new Size(231, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnDoiMon = new Button
            {
                Text = "Đổi món",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(92, 131, 116),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(28, 242),
                Size = new Size(197, 36)
            };
            btnDoiMon.FlatAppearance.BorderSize = 0;

            btnDoiMon.Click += async (_, _) => await UpdateBalanceAsync(rewardId);
            card.Controls.Add(picAnh);
            card.Controls.Add(lblTenMon);
            card.Controls.Add(lblDiemCan);
            card.Controls.Add(btnDoiMon);

            return card;
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void flpQuaDoiDiem_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
