using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Client.Layout
{
    public partial class TichDiemForm : Form
    {
        public TichDiemForm()
        {
            InitializeComponent();
        }

        private void TichDiemForm_Load(object sender, EventArgs e)
        {
            CapNhatThongTinKhach();
            NapDanhSachMonDoiDiem();
        }

        private void CapNhatThongTinKhach()
        {
            string email = MainForm.EmailHienTai?.Trim() ?? "";
            lblEmailKhach.Text = string.IsNullOrEmpty(email)
                ? "Email: Chưa đăng nhập"
                : $"Email: {email}";

            int diemHienTai = LayDiemHienTai();
            lblDiemHienTai.Text = $"Điểm hiện có: {diemHienTai}";
        }

        private int LayDiemHienTai()
        {
            string email = MainForm.EmailHienTai?.Trim() ?? "";
            if (!string.IsNullOrEmpty(email) && MainForm.DanhSachDiemKhach.TryGetValue(email, out int diem))
            {
                return diem;
            }
            return 0;
        }

        private void NapDanhSachMonDoiDiem()
        {
            flpQuaDoiDiem.Controls.Clear();

            (string tenMon, int diemCanDoi, string tenFileAnh)[] danhSachQua =
                {
                    ("Nước suối Aquafina / Lavie", 10, "nuoc_suoi.png"),
                    ("Coca-Cola (Lon)", 15, "cocacola.png"),
                    ("Bia Tiger Bạc (Lon)", 20, "bia_tiger_bac.png"),
                    ("Bia Heineken Silver (Lon)", 22, "bia_heineken_silver.png"),
                    ("Strongbow Táo / Dâu (Chai)", 25, "strongbow.png"),
                    ("Đậu hũ chiên giòn mắm hành", 35, "dau_hu_mam_hanh.jpg"),
                    ("Khoai tây chiên bơ tỏi", 35, "khoai_tay_bo_toi.jpg"),
                    ("Chân gà sả tắc", 50, "chan_ga_sa_tac.jpg"),
                    ("Nghêu hấp sả ớt", 50, "ngheu_hap_sa.jpg"),
                    ("Cơm chiên hải sản", 60, "com_chien_hai_san.jpg"),
                    ("Gỏi xoài khô cá sặc", 60, "goi_xoai_ca_sac.jpg"),
                    ("Lẩu gà lá é", 160, "lau_ga_la_e.jpg")
                };

            foreach (var qua in danhSachQua)
            {
                flpQuaDoiDiem.Controls.Add(TaoTheDoiDiem(qua.tenMon, qua.diemCanDoi, qua.tenFileAnh));
            }
        }

        private Panel TaoTheDoiDiem(string tenMon, int diemCanDoi, string tenFileAnh)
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
                picAnh.Image = Image.FromStream(fs);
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

            btnDoiMon.Click += (_, _) =>
            {
                string email = MainForm.EmailHienTai?.Trim() ?? "";
                int diemHienTai = LayDiemHienTai();

                if (diemHienTai >= diemCanDoi)
                {
                    int diemConLai = diemHienTai - diemCanDoi;
                    if (!string.IsNullOrEmpty(email))
                    {
                        MainForm.DanhSachDiemKhach[email] = diemConLai;
                    }
                    lblDiemHienTai.Text = $"Điểm hiện có: {diemConLai}";
                    MessageBox.Show(
                        $"Đổi món \"{tenMon}\" thành công!\nSố điểm còn lại: {diemConLai} điểm.",
                        "Đổi điểm thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Bạn chưa đủ điểm để đổi món này!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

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
