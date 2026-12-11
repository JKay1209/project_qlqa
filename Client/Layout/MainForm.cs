using Client.Layout.Inventory;
using Client.LayoutLogics.Auth;
using Client.LayoutLogics.IncomeReport;
using Client.LayoutLogics.Inventory;
using Client.Security;
using project_qlqa;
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

        public MainForm()
        {
            InitializeComponent();
            lblWelcome.Text = "Xin chào, " + SessionManager.DisplayName;
            btnRegisterAccount.Visible = SessionManager.Role == UserRole.Admin;   // ẩn với người khác
            btnIncomeReport.Visible = IncomeReportLogic.CanView(SessionManager.Role);
            btnInventory.Visible = InventoryLogic.CanView(SessionManager.Role);
            if (btnInventory.Visible)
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


        private void btnRegisterAccount_Click(object sender, EventArgs e)
        {
            using var form = new RegisterForm();
            form.ShowDialog(this);  // dialog: Admin tạo xong quay lại MainForm
        }

        private async void btnLogout_Click(object sender, EventArgs e)
        {
            btnLogout.Enabled = false;
            await new AuthLogic().LogoutAsync();

            var login = Application.OpenForms.OfType<main>().FirstOrDefault();
            if (login is null) { login = new main(); login.Show(); }
            else { login.ResetForm(); login.Show(); login.Activate(); }

            Close();
        }

        private void btnSelectTable_Click(object sender, EventArgs e)
        {
            this.Hide();
            TableSelectionForm table_selection = new TableSelectionForm();
            table_selection.Show();
            table_selection.FormClosed += (s, args) => this.Close();
        }

        private void btnIncomeReport_Click(object sender, EventArgs e)
        {
            IncomeReport.IncomeReportForm income_report= new IncomeReport.IncomeReportForm();
            income_report.ShowDialog(this);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            lblStockAlert.Text = "";
            using var form = new InventoryForm();
            form.ShowDialog(this);
        }
    }
}
