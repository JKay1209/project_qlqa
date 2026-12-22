using Client.Layout.Auth;
using Client.Layout.Inventory;
using Client.Layout.Menu;
using Client.Layout.Simulation;
using Client.Layout.Table;
using Client.LayoutLogics.Auth;
using Client.LayoutLogics.IncomeReport;
using Client.LayoutLogics.Inventory;
using Client.LayoutLogics.Simulation;
using Client.Security;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;

namespace Client.Layout
{
    public partial class MainForm : Form
    {
        private readonly InventoryLogic _stockLogic = new();
        public static string EmailHienTai = "";
        public static Dictionary<string, string> MapTaiKhoanEmail = new Dictionary<string, string>();
        public static Dictionary<string, int> DanhSachDiemKhach = new Dictionary<string, int>();

        public MainForm() : this(string.Empty)
        {
        }

        public MainForm(string tenDangNhap)
        {
            InitializeComponent();
            lblWelcome.Text = string.IsNullOrWhiteSpace(tenDangNhap)
                ? "Xin chào, Quản trị viên"
                : "Xin chào, " + tenDangNhap.Trim();
            if (InventoryLogic.CanView(SessionManager.Role))
            {
                // Nhận cảnh báo ở bất kỳ màn hình nào, không cần mở form kho
                _stockLogic.Alerted += e =>
                {
                    if (!IsDisposed && IsHandleCreated)
                        BeginInvoke(() => lblStockAlert.Text = InventoryLogic.AlertText(e));   // luồng nền -> BeginInvoke
                };
                _stockLogic.Start();
                FormClosed += (_, _) => _stockLogic.Dispose();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private async void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            btnLogout.Enabled = false;
            await new AuthLogic().LogoutAsync();
            EmailHienTai = "";

            var login = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            foreach (Form openForm in Application.OpenForms.Cast<Form>().ToList())
            {
                if (openForm != this && openForm != login)
                    openForm.Close();
            }

            if (login is null)
            {
                login = new LoginForm();
                login.Show();
            }
            else
            {
                login.ResetForm();
                login.Show();
                login.Activate();
            }

            Close();
        }

        private void btnSelectTable_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var tableSelection = new TableSelectionForm())
            {
                tableSelection.ShowDialog(this);
            }
            this.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var menuForm = new MenuForm())
            {
                menuForm.ShowDialog(this);
            }
            this.Show();
        }

        private void btnLoyalty_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var tichDiemForm = new TichDiemForm())
            {
                tichDiemForm.ShowDialog(this);
            }
            this.Show();
        }
    }
}
