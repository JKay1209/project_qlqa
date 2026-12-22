namespace Client.Layout.Auth
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            panelLogin = new Panel();
            lblSubTitle = new Label();
            linkForgot = new LinkLabel();
            btnOpenRegister = new LinkLabel();
            btnLogin = new Button();
            chkRemember = new CheckBox();
            txtPass = new TextBox();
            lblPass = new Label();
            txtUser = new TextBox();
            lblUser = new Label();
            lblTitle = new Label();
            picLogo = new PictureBox();
            panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.FromArgb(150, 255, 255, 255);
            panelLogin.Controls.Add(lblSubTitle);
            panelLogin.Controls.Add(linkForgot);
            panelLogin.Controls.Add(btnOpenRegister);
            panelLogin.Controls.Add(btnLogin);
            panelLogin.Controls.Add(chkRemember);
            panelLogin.Controls.Add(txtPass);
            panelLogin.Controls.Add(lblPass);
            panelLogin.Controls.Add(txtUser);
            panelLogin.Controls.Add(lblUser);
            panelLogin.Controls.Add(lblTitle);
            panelLogin.Controls.Add(picLogo);
            panelLogin.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            panelLogin.Location = new Point(528, 26);
            panelLogin.Margin = new Padding(6);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(448, 766);
            panelLogin.TabIndex = 0;
            panelLogin.Paint += panel1_Paint;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblSubTitle.ForeColor = SystemColors.GrayText;
            lblSubTitle.Location = new Point(97, 233);
            lblSubTitle.Margin = new Padding(6, 0, 6, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(248, 30);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Chào mừng bạn quay lại";
            lblSubTitle.Click += lblSubTitle_Click;
            // 
            // linkForgot
            // 
            linkForgot.AutoSize = true;
            linkForgot.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 163);
            linkForgot.Location = new Point(113, 668);
            linkForgot.Margin = new Padding(6, 0, 6, 0);
            linkForgot.Name = "linkForgot";
            linkForgot.Size = new Size(205, 36);
            linkForgot.TabIndex = 10;
            linkForgot.TabStop = true;
            linkForgot.Text = "Quên mật khẩu?";
            linkForgot.LinkClicked += linkForgot_LinkClicked;
            // 
            // btnOpenRegister
            // 
            btnOpenRegister.AutoSize = true;
            btnOpenRegister.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnOpenRegister.Location = new Point(97, 710);
            btnOpenRegister.Margin = new Padding(6, 0, 6, 0);
            btnOpenRegister.Name = "btnOpenRegister";
            btnOpenRegister.RightToLeft = RightToLeft.No;
            btnOpenRegister.Size = new Size(238, 36);
            btnOpenRegister.TabIndex = 11;
            btnOpenRegister.TabStop = true;
            btnOpenRegister.Text = "Đăng ký tài khoản";
            btnOpenRegister.Click += btnOpenRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.HotTrack;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(41, 576);
            btnLogin.Margin = new Padding(6);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(360, 85);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chkRemember.ForeColor = SystemColors.GrayText;
            chkRemember.Location = new Point(41, 527);
            chkRemember.Margin = new Padding(6);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(151, 34);
            chkRemember.TabIndex = 8;
            chkRemember.Text = "Ghi nhớ tôi";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
            txtPass.Location = new Point(41, 457);
            txtPass.Margin = new Padding(6);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(355, 47);
            txtPass.TabIndex = 7;
            txtPass.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblPass.Location = new Point(41, 418);
            lblPass.Margin = new Padding(6, 0, 6, 0);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(115, 32);
            lblPass.TabIndex = 6;
            lblPass.Text = "Mật khẩu";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
            txtUser.Location = new Point(41, 329);
            txtUser.Margin = new Padding(6);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(357, 47);
            txtUser.TabIndex = 4;
            txtUser.TextChanged += textBox1_TextChanged;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblUser.Location = new Point(39, 290);
            lblUser.Margin = new Padding(6, 0, 6, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(115, 32);
            lblUser.TabIndex = 3;
            lblUser.Text = "Tài khoản";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.Location = new Point(6, 196);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(443, 37);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Đăng nhập vào tài khoản của bạn";
            lblTitle.Click += lblTitle_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.InitialImage = null;
            picLogo.Location = new Point(83, 26);
            picLogo.Margin = new Padding(6);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(262, 207);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // main
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1493, 830);
            Controls.Add(panelLogin);
            Margin = new Padding(6, 4, 6, 4);
            MinimumSize = new Size(1216, 901);
            Name = "main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Quán Ăn";
            Load += main_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblSubTitle;
        private TextBox txtUser;
        private Label lblUser;
        private TextBox txtPass;
        private Label lblPass;
        private Button btnLogin;
        private CheckBox chkRemember;
        private LinkLabel linkForgot;
        private LinkLabel btnOpenRegister;
    }
}
