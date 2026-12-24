namespace Client.Layout.Menu
{
    partial class MenuForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlLeft = new Panel();
            flpMonAn = new FlowLayoutPanel();
            flpMonUong = new FlowLayoutPanel();
            pnlCategory = new Panel();
            btnPay = new Button();
            btnMonAn = new Button();
            btnMonUong = new Button();
            pnlRight = new Panel();
            lstOrderedItems = new ListBox();
            pnlRightFooter = new Panel();
            btnRemoveItem = new Button();
            btnConfirm = new Button();
            lblTotalPrice = new Label();
            lblOrderedHeader = new Label();
            pnlHeader.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlCategory.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlRightFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(122, 74, 42);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1097, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1097, 75);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THỰC ĐƠN - BÀN 01";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.WhiteSmoke;
            pnlLeft.Controls.Add(flpMonAn);
            pnlLeft.Controls.Add(flpMonUong);
            pnlLeft.Controls.Add(pnlCategory);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 75);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(754, 752);
            pnlLeft.TabIndex = 1;
            // 
            // flpMonAn
            // 
            flpMonAn.AutoScroll = true;
            flpMonAn.BackColor = Color.WhiteSmoke;
            flpMonAn.Dock = DockStyle.Fill;
            flpMonAn.Location = new Point(0, 66);
            flpMonAn.Margin = new Padding(3, 4, 3, 4);
            flpMonAn.Name = "flpMonAn";
            flpMonAn.Padding = new Padding(14, 16, 14, 16);
            flpMonAn.Size = new Size(754, 686);
            flpMonAn.TabIndex = 1;
            flpMonAn.Paint += flpMonAn_Paint;
            // 
            // flpMonUong
            // 
            flpMonUong.AutoScroll = true;
            flpMonUong.BackColor = Color.WhiteSmoke;
            flpMonUong.Dock = DockStyle.Fill;
            flpMonUong.Location = new Point(0, 66);
            flpMonUong.Margin = new Padding(3, 4, 3, 4);
            flpMonUong.Name = "flpMonUong";
            flpMonUong.Padding = new Padding(14, 16, 14, 16);
            flpMonUong.Size = new Size(754, 686);
            flpMonUong.TabIndex = 2;
            flpMonUong.Visible = false;
            // 
            // pnlCategory
            // 
            pnlCategory.BackColor = Color.White;
            pnlCategory.BorderStyle = BorderStyle.FixedSingle;
            pnlCategory.Controls.Add(btnPay);
            pnlCategory.Controls.Add(btnMonAn);
            pnlCategory.Controls.Add(btnMonUong);
            pnlCategory.Dock = DockStyle.Top;
            pnlCategory.Location = new Point(0, 0);
            pnlCategory.Margin = new Padding(3, 4, 3, 4);
            pnlCategory.Name = "pnlCategory";
            pnlCategory.Size = new Size(754, 66);
            pnlCategory.TabIndex = 0;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(122, 74, 42);
            btnPay.Cursor = Cursors.Hand;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(576, 3);
            btnPay.Margin = new Padding(3, 4, 3, 4);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(171, 56);
            btnPay.TabIndex = 3;
            btnPay.Text = "Thanh Toán";
            btnPay.UseVisualStyleBackColor = false;
            // 
            // btnMonAn
            // 
            btnMonAn.BackColor = Color.FromArgb(122, 74, 42);
            btnMonAn.Cursor = Cursors.Hand;
            btnMonAn.FlatAppearance.BorderSize = 0;
            btnMonAn.FlatStyle = FlatStyle.Flat;
            btnMonAn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMonAn.ForeColor = Color.White;
            btnMonAn.Location = new Point(23, 9);
            btnMonAn.Margin = new Padding(3, 4, 3, 4);
            btnMonAn.Name = "btnMonAn";
            btnMonAn.Size = new Size(149, 45);
            btnMonAn.TabIndex = 0;
            btnMonAn.Text = "Món ăn";
            btnMonAn.UseVisualStyleBackColor = false;
            btnMonAn.Click += btnMonAn_Click;
            // 
            // btnMonUong
            // 
            btnMonUong.BackColor = Color.FromArgb(230, 224, 218);
            btnMonUong.Cursor = Cursors.Hand;
            btnMonUong.FlatAppearance.BorderSize = 0;
            btnMonUong.FlatStyle = FlatStyle.Flat;
            btnMonUong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMonUong.ForeColor = Color.FromArgb(82, 46, 24);
            btnMonUong.Location = new Point(183, 9);
            btnMonUong.Margin = new Padding(3, 4, 3, 4);
            btnMonUong.Name = "btnMonUong";
            btnMonUong.Size = new Size(149, 45);
            btnMonUong.TabIndex = 1;
            btnMonUong.Text = "Món uống";
            btnMonUong.UseVisualStyleBackColor = false;
            btnMonUong.Click += btnMonUong_Click;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(lstOrderedItems);
            pnlRight.Controls.Add(pnlRightFooter);
            pnlRight.Controls.Add(lblOrderedHeader);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(754, 75);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14, 16, 14, 27);
            pnlRight.Size = new Size(343, 752);
            pnlRight.TabIndex = 2;
            // 
            // lstOrderedItems
            // 
            lstOrderedItems.BorderStyle = BorderStyle.FixedSingle;
            lstOrderedItems.Dock = DockStyle.Fill;
            lstOrderedItems.Font = new Font("Segoe UI", 10F);
            lstOrderedItems.FormattingEnabled = true;
            lstOrderedItems.IntegralHeight = false;
            lstOrderedItems.Location = new Point(14, 64);
            lstOrderedItems.Margin = new Padding(3, 4, 3, 4);
            lstOrderedItems.Name = "lstOrderedItems";
            lstOrderedItems.Size = new Size(313, 464);
            lstOrderedItems.TabIndex = 1;
            lstOrderedItems.DoubleClick += lstOrderedItems_DoubleClick;
            // 
            // pnlRightFooter
            // 
            pnlRightFooter.Controls.Add(btnRemoveItem);
            pnlRightFooter.Controls.Add(btnConfirm);
            pnlRightFooter.Controls.Add(lblTotalPrice);
            pnlRightFooter.Dock = DockStyle.Bottom;
            pnlRightFooter.Location = new Point(14, 528);
            pnlRightFooter.Margin = new Padding(3, 4, 3, 4);
            pnlRightFooter.Name = "pnlRightFooter";
            pnlRightFooter.Size = new Size(313, 195);
            pnlRightFooter.TabIndex = 2;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.FromArgb(245, 183, 177);
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.FromArgb(120, 40, 31);
            btnRemoveItem.Location = new Point(0, 8);
            btnRemoveItem.Margin = new Padding(3, 4, 3, 4);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(313, 48);
            btnRemoveItem.TabIndex = 0;
            btnRemoveItem.Text = "Xóa món";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(122, 74, 42);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(0, 117);
            btnConfirm.Margin = new Padding(3, 4, 3, 4);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(313, 56);
            btnConfirm.TabIndex = 2;
            btnConfirm.Text = "Xác nhận";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalPrice.ForeColor = Color.FromArgb(192, 57, 43);
            lblTotalPrice.Location = new Point(0, 64);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(313, 40);
            lblTotalPrice.TabIndex = 1;
            lblTotalPrice.Text = "Tổng tiền: 0 đ";
            lblTotalPrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOrderedHeader
            // 
            lblOrderedHeader.Dock = DockStyle.Top;
            lblOrderedHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrderedHeader.ForeColor = Color.FromArgb(82, 46, 24);
            lblOrderedHeader.Location = new Point(14, 16);
            lblOrderedHeader.Name = "lblOrderedHeader";
            lblOrderedHeader.Size = new Size(313, 48);
            lblOrderedHeader.TabIndex = 0;
            lblOrderedHeader.Text = "MÓN ĐÃ ĐẶT";
            lblOrderedHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1097, 827);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 651);
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thực đơn chọn món";
            pnlHeader.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlCategory.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRightFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlCategory;
        private System.Windows.Forms.Button btnMonAn;
        private System.Windows.Forms.Button btnMonUong;
        private System.Windows.Forms.FlowLayoutPanel flpMonAn;
        private System.Windows.Forms.FlowLayoutPanel flpMonUong;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblOrderedHeader;
        private System.Windows.Forms.ListBox lstOrderedItems;
        private System.Windows.Forms.Panel pnlRightFooter;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnConfirm;
        private Button btnPay;
    }
}