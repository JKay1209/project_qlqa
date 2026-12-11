namespace Client.Layout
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlCategory = new System.Windows.Forms.Panel();
            this.btnMonAn = new System.Windows.Forms.Button();
            this.btnMonUong = new System.Windows.Forms.Button();
            this.flpMonAn = new System.Windows.Forms.FlowLayoutPanel();
            this.flpMonUong = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lstOrderedItems = new System.Windows.Forms.ListBox();
            this.pnlRightFooter = new System.Windows.Forms.Panel();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblOrderedHeader = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlRightFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(74)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(960, 56);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(960, 56);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THỰC ĐƠN - BÀN 01";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlLeft.Controls.Add(this.flpMonAn);
            this.pnlLeft.Controls.Add(this.flpMonUong);
            this.pnlLeft.Controls.Add(this.pnlCategory);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 56);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(660, 564);
            this.pnlLeft.TabIndex = 1;
            // 
            // pnlCategory
            // 
            this.pnlCategory.BackColor = System.Drawing.Color.White;
            this.pnlCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCategory.Controls.Add(this.btnMonAn);
            this.pnlCategory.Controls.Add(this.btnMonUong);
            this.pnlCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategory.Location = new System.Drawing.Point(0, 0);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.Size = new System.Drawing.Size(660, 50);
            this.pnlCategory.TabIndex = 0;
            // 
            // btnMonAn
            // 
            this.btnMonAn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(74)))), ((int)(((byte)(42)))));
            this.btnMonAn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMonAn.FlatAppearance.BorderSize = 0;
            this.btnMonAn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonAn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMonAn.ForeColor = System.Drawing.Color.White;
            this.btnMonAn.Location = new System.Drawing.Point(20, 7);
            this.btnMonAn.Name = "btnMonAn";
            this.btnMonAn.Size = new System.Drawing.Size(130, 34);
            this.btnMonAn.TabIndex = 0;
            this.btnMonAn.Text = "Món ăn";
            this.btnMonAn.UseVisualStyleBackColor = false;
            this.btnMonAn.Click += new System.EventHandler(this.btnMonAn_Click);
            // 
            // btnMonUong
            // 
            this.btnMonUong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(218)))));
            this.btnMonUong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMonUong.FlatAppearance.BorderSize = 0;
            this.btnMonUong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonUong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMonUong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(46)))), ((int)(((byte)(24)))));
            this.btnMonUong.Location = new System.Drawing.Point(160, 7);
            this.btnMonUong.Name = "btnMonUong";
            this.btnMonUong.Size = new System.Drawing.Size(130, 34);
            this.btnMonUong.TabIndex = 1;
            this.btnMonUong.Text = "Món uống";
            this.btnMonUong.UseVisualStyleBackColor = false;
            this.btnMonUong.Click += new System.EventHandler(this.btnMonUong_Click);
            // 
            // flpMonAn
            // 
            this.flpMonAn.AutoScroll = true;
            this.flpMonAn.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpMonAn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMonAn.Location = new System.Drawing.Point(0, 50);
            this.flpMonAn.Name = "flpMonAn";
            this.flpMonAn.Padding = new System.Windows.Forms.Padding(12);
            this.flpMonAn.Size = new System.Drawing.Size(660, 514);
            this.flpMonAn.TabIndex = 1;
            // 
            // flpMonUong
            // 
            this.flpMonUong.AutoScroll = true;
            this.flpMonUong.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpMonUong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMonUong.Location = new System.Drawing.Point(0, 50);
            this.flpMonUong.Name = "flpMonUong";
            this.flpMonUong.Padding = new System.Windows.Forms.Padding(12);
            this.flpMonUong.Size = new System.Drawing.Size(660, 514);
            this.flpMonUong.TabIndex = 2;
            this.flpMonUong.Visible = false;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRight.Controls.Add(this.lstOrderedItems);
            this.pnlRight.Controls.Add(this.pnlRightFooter);
            this.pnlRight.Controls.Add(this.lblOrderedHeader);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(660, 56);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(12, 12, 12, 20);
            this.pnlRight.Size = new System.Drawing.Size(300, 564);
            this.pnlRight.TabIndex = 2;
            // 
            // lstOrderedItems
            // 
            this.lstOrderedItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstOrderedItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstOrderedItems.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstOrderedItems.FormattingEnabled = true;
            this.lstOrderedItems.IntegralHeight = false;
            this.lstOrderedItems.ItemHeight = 17;
            this.lstOrderedItems.Location = new System.Drawing.Point(12, 48);
            this.lstOrderedItems.Name = "lstOrderedItems";
            this.lstOrderedItems.Size = new System.Drawing.Size(274, 348);
            this.lstOrderedItems.TabIndex = 1;
            this.lstOrderedItems.DoubleClick += new System.EventHandler(this.lstOrderedItems_DoubleClick);
            // 
            // pnlRightFooter
            // 
            this.pnlRightFooter.Controls.Add(this.btnRemoveItem);
            this.pnlRightFooter.Controls.Add(this.btnConfirm);
            this.pnlRightFooter.Controls.Add(this.lblTotalPrice);
            this.pnlRightFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRightFooter.Location = new System.Drawing.Point(12, 396);
            this.pnlRightFooter.Name = "pnlRightFooter";
            this.pnlRightFooter.Size = new System.Drawing.Size(274, 146);
            this.pnlRightFooter.TabIndex = 2;
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(183)))), ((int)(((byte)(177)))));
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(40)))), ((int)(((byte)(31)))));
            this.btnRemoveItem.Location = new System.Drawing.Point(0, 6);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(274, 36);
            this.btnRemoveItem.TabIndex = 0;
            this.btnRemoveItem.Text = "Xóa món";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(74)))), ((int)(((byte)(42)))));
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(0, 88);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(274, 42);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Xác nhận";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(0, 48);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(274, 30);
            this.lblTotalPrice.TabIndex = 1;
            this.lblTotalPrice.Text = "Tổng tiền: 0 đ";
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOrderedHeader
            // 
            this.lblOrderedHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrderedHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderedHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(46)))), ((int)(((byte)(24)))));
            this.lblOrderedHeader.Location = new System.Drawing.Point(12, 12);
            this.lblOrderedHeader.Name = "lblOrderedHeader";
            this.lblOrderedHeader.Size = new System.Drawing.Size(274, 36);
            this.lblOrderedHeader.TabIndex = 0;
            this.lblOrderedHeader.Text = "MÓN ĐÃ ĐẶT";
            this.lblOrderedHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thực đơn chọn món";
            this.pnlHeader.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlCategory.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRightFooter.ResumeLayout(false);
            this.ResumeLayout(false);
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
    }
}