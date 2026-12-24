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
        public MainForm() : this(string.Empty)
        {
        }

        public MainForm(string tenDangNhap)
        {
            InitializeComponent();
            lblWelcome.Text = string.IsNullOrWhiteSpace(tenDangNhap)
                ? "Xin chào, Quản trị viên"
                : "Xin chào, " + tenDangNhap.Trim();
            var role = SessionManager.Role;
            btnSelectTable.Visible = role is UserRole.Admin or UserRole.Manager or UserRole.Waiter or UserRole.Cashier;
            btnLoyalty.Visible = LayoutLogics.Payment.PaymentLogic.CanPay(role);
            btnMenu.Text = "Xem thực đơn";
            var modules = new FlowLayoutPanel { Location = new Point(605, 48), Size = new Size(225, 460), AutoScroll = true };
            Controls.Add(modules);
            MinimumSize = Size;
            void LayoutModules()
            {
                int width = modules.Controls.Count == 0 ? pnlMain.Width : pnlMain.Width + modules.Width + 20;
                pnlMain.Left = Math.Max(0, (ClientSize.Width - width) / 2);
                pnlMain.Top = Math.Max(0, (ClientSize.Height - pnlMain.Height) / 2);
                modules.Location = new Point(pnlMain.Right + 20, pnlMain.Top);
            }
            Resize += (_, _) => LayoutModules();
            void AddModule(string title, Func<Form> create)
            {
                var button = new Button { Text = title, Size = new Size(195, 47), Margin = new Padding(6),
                    BackColor = Color.White, ForeColor = Color.FromArgb(80, 47, 30), FlatStyle = FlatStyle.Flat };
                button.Click += (_, _) => { using var form = create(); form.ShowDialog(this); };
                modules.Controls.Add(button);
            }
            if (LayoutLogics.Kitchen.KitchenLogic.CanOperate) AddModule("Bếp", () => new Kitchen.KitchenForm());
            if (InventoryLogic.CanView(role)) AddModule("Kho nguyên liệu", () => new InventoryForm());
            if (IncomeReportLogic.CanView(role)) AddModule("Báo cáo doanh thu", () => new IncomeReport.IncomeReportForm());
            if (SimulationLogic.CanView(role)) AddModule("Mô phỏng kinh doanh", () => new SimulationForm());
            if (LayoutLogics.Menu.MenuLogic.CanManage) AddModule("Thực đơn và ưu đãi", () => new CatalogForm());
            if (role == UserRole.Admin) AddModule("Tạo tài khoản", () => new RegisterForm());
            LayoutModules();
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
