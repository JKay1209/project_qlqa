using Client.Security;
using Client.Services;
using Shared.Enums;
using Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Client.LayoutLogics.Auth;



namespace Client.Layout
{
    public partial class RegisterForm : Form
    {

        private readonly AuthService _auth = new AuthService();

        public sealed class RoleItem
        {
            public string Text { get; }
            public UserRole Value { get; }

            public RoleItem(string text, UserRole value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString() => Text;
        }

        private readonly AuthLogic _logic = new();

        public RegisterForm()
        {
            InitializeComponent();

            var roles = new List<RoleItem>
            {
                new("Admin (Quản trị viên)", UserRole.Admin),
                new("Quản lý",               UserRole.Manager),
                new("Thu ngân",              UserRole.Cashier),
                new("Bếp",                   UserRole.Kitchen),
                new("Phục vụ",               UserRole.Waiter),
                new("Khách hàng",            UserRole.Customer),
            };

            // Khớp Server: chỉ Admin đã đăng nhập được chọn vai trò; người khác chỉ được Khách hàng
            bool isAdmin = SessionManager.IsLoggedIn && SessionManager.Role == UserRole.Admin;
            if (!isAdmin)
                roles = roles.Where(r => r.Value == UserRole.Customer).ToList();

            cmbRole.DisplayMember = nameof(RoleItem.Text);
            cmbRole.ValueMember = nameof(RoleItem.Value);
            cmbRole.DataSource = roles;

            // Không cần hiển thị lựa chọn vai trò cho người đăng ký công khai.
            cmbRole.Visible = true;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string display = txtDisplayName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text;

            if (username == "" || display == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            if (pass != txtConfirmPassword.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.");
                return;
            }

            if (cmbRole.SelectedItem is not RoleItem selected)
            {
                MessageBox.Show("Vui lòng chọn vai trò.");
                return;
            }

            if (!string.IsNullOrEmpty(email) &&
                MainForm.MapTaiKhoanEmail.Values.Any(existingEmail => string.Equals(existingEmail, email, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Email này đã được sử dụng để đăng ký tài khoản.");
                return;
            }

            btnRegister.Enabled = false;
            try
            {
                var (ok, error) = await _logic.RegisterAsync(
                    username, pass, display, selected.Value,
                    email == "" ? null : email);

                if (ok)
                {
                    if (!string.IsNullOrEmpty(email))
                    {
                        MainForm.MapTaiKhoanEmail[username] = email;
                        MainForm.DanhSachDiemKhach[email] = 0;
                    }

                    MessageBox.Show("Tạo tài khoản thành công.");

                    main loginForm = new main();

                    loginForm.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(error);
                }
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }
        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            main loginForm = new main();

            this.Close();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

    }
}
