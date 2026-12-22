namespace Client.Layout.Auth
{
    partial class ResetPasswordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResetPasswordForm));
            label1 = new Label();
            label2 = new Label();
            txtNewPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            label3 = new Label();
            btnResetPassword = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(375, 66);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(380, 51);
            label1.TabIndex = 0;
            label1.Text = "ĐẶT LẠI MẬT KHẨU";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(375, 151);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(201, 41);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu mới";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(375, 243);
            txtNewPassword.Margin = new Padding(6, 6, 6, 6);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(349, 39);
            txtNewPassword.TabIndex = 2;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(375, 407);
            txtConfirmPassword.Margin = new Padding(6, 6, 6, 6);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(349, 39);
            txtConfirmPassword.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(375, 322);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(270, 41);
            label3.TabIndex = 4;
            label3.Text = "Xác nhận mật khẩu";
            // 
            // btnResetPassword
            // 
            btnResetPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnResetPassword.Location = new Point(375, 497);
            btnResetPassword.Margin = new Padding(6, 6, 6, 6);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(275, 64);
            btnResetPassword.TabIndex = 5;
            btnResetPassword.Text = "ĐỔI MẬT KHẨU";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // ResetPasswordForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1085, 609);
            Controls.Add(btnResetPassword);
            Controls.Add(label3);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Margin = new Padding(6, 6, 6, 6);
            Name = "ResetPasswordForm";
            Text = "ResetPasswordform";
            Load += ResetPasswordform_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private Label label3;
        private Button btnResetPassword;
    }
}