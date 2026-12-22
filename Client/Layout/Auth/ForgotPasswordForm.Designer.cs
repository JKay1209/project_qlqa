namespace Client.Layout.Auth
{
    partial class ForgotPasswordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPasswordForm));
            label1 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            btnSendOTP = new Button();
            lblOTP = new Label();
            txtOTP = new TextBox();
            btnVerifyOTP = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(377, 105);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(341, 51);
            label1.TabIndex = 0;
            label1.Text = "QUÊN MẬT KHẨU";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(295, 237);
            txtEmail.Margin = new Padding(6, 6, 6, 6);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(414, 39);
            txtEmail.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(295, 194);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(75, 36);
            label2.TabIndex = 2;
            label2.Text = "Email";
            // 
            // btnSendOTP
            // 
            btnSendOTP.Location = new Point(295, 318);
            btnSendOTP.Margin = new Padding(6, 6, 6, 6);
            btnSendOTP.Name = "btnSendOTP";
            btnSendOTP.Size = new Size(139, 49);
            btnSendOTP.TabIndex = 3;
            btnSendOTP.Text = "Gửi OTP";
            btnSendOTP.UseVisualStyleBackColor = true;
            btnSendOTP.Click += btnSendOtp_Click;
            // 
            // lblOTP
            // 
            lblOTP.AutoSize = true;
            lblOTP.Location = new Point(295, 401);
            lblOTP.Margin = new Padding(6, 0, 6, 0);
            lblOTP.Name = "lblOTP";
            lblOTP.Size = new Size(98, 32);
            lblOTP.TabIndex = 4;
            lblOTP.Text = "Mã OTP";
            // 
            // txtOTP
            // 
            txtOTP.Location = new Point(295, 439);
            txtOTP.Margin = new Padding(6, 6, 6, 6);
            txtOTP.Name = "txtOTP";
            txtOTP.Size = new Size(414, 39);
            txtOTP.TabIndex = 5;
            // 
            // btnVerifyOTP
            // 
            btnVerifyOTP.Location = new Point(295, 523);
            btnVerifyOTP.Margin = new Padding(6, 6, 6, 6);
            btnVerifyOTP.Name = "btnVerifyOTP";
            btnVerifyOTP.Size = new Size(173, 49);
            btnVerifyOTP.TabIndex = 6;
            btnVerifyOTP.Text = "Xác thực OTP";
            btnVerifyOTP.UseVisualStyleBackColor = true;
            btnVerifyOTP.Click += btnVerifyOTP_Click;
            // 
            // ForgotPasswordForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1085, 609);
            Controls.Add(btnVerifyOTP);
            Controls.Add(txtOTP);
            Controls.Add(lblOTP);
            Controls.Add(btnSendOTP);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            DoubleBuffered = true;
            Margin = new Padding(6, 6, 6, 6);
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "a";
            Load += ForgotPasswordForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private Button btnSendOTP;
        private Label lblOTP;
        private TextBox txtOTP;
        private Button btnVerifyOTP;
    }
}