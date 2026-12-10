using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Client.Layout
{
    public partial class TableSelectionForm : Form
    {
        private Image _placeholderTableImage;

        /// <summary>
        /// Sự kiện phát ra khi người dùng chọn một bàn trống (truyền số bàn sang giao diện chọn món).
        /// </summary>
        public event Action<int> TableSelected;

        /// <summary>
        /// Số bàn vừa được chọn.
        /// </summary>
        public int SelectedTableNumber { get; private set; }

        public TableSelectionForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            EnsureTableImages();
        }

        /// <summary>
        /// Cập nhật trạng thái một bàn (trống hoặc có khách) trên giao diện.
        /// </summary>
        public void SetTableStatus(int tableNumber, bool isOccupied)
        {
            Panel pnlCard = FindControl<Panel>($"pnlTable{tableNumber}");
            PictureBox picTable = FindControl<PictureBox>($"picTable{tableNumber}");
            Label lblTable = FindControl<Label>($"lblTable{tableNumber}");

            Cursor cursor = isOccupied ? Cursors.Default : Cursors.Hand;
            Color textColor = isOccupied ? Color.Red : Color.Green;

            if (pnlCard != null)
            {
                pnlCard.Cursor = cursor;
            }

            if (picTable != null)
            {
                picTable.Cursor = cursor;
            }

            if (lblTable != null)
            {
                lblTable.Cursor = cursor;
                lblTable.ForeColor = textColor;
            }
        }

        private void EnsureTableImages()
        {
            Image fallbackTemplate = pictureBox1.BackgroundImage ?? pictureBox1.Image;

            foreach (Control card in flpTables.Controls)
            {
                foreach (Control child in card.Controls)
                {
                    if (child is PictureBox pic && pic.BackgroundImage == null && pic.Image == null)
                    {
                        if (fallbackTemplate == null)
                        {
                            _placeholderTableImage ??= CreatePlaceholderTableImage(120, 100);
                            fallbackTemplate = _placeholderTableImage;
                        }

                        pic.BackgroundImage = fallbackTemplate;
                    }
                }
            }
        }

        private static Bitmap CreatePlaceholderTableImage(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Brush chairBrush = new SolidBrush(Color.FromArgb(166, 124, 82)))
                using (Brush tableBrush = new SolidBrush(Color.FromArgb(122, 74, 42)))
                using (Pen borderPen = new Pen(Color.FromArgb(82, 46, 24), 2f))
                {
                    // Hai ghế trên và dưới
                    g.FillRectangle(chairBrush, 42, 10, 36, 12);
                    g.FillRectangle(chairBrush, 42, 78, 36, 12);

                    // Mặt bàn
                    Rectangle tableRect = new Rectangle(24, 26, 72, 48);
                    g.FillRectangle(tableBrush, tableRect);
                    g.DrawRectangle(borderPen, tableRect);
                }
            }

            return bmp;
        }

        private void TableCard_Click(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control == null || !int.TryParse(control.Tag?.ToString(), out int tableNumber))
            {
                return;
            }

            Label lblTable = FindControl<Label>($"lblTable{tableNumber}");
            bool isOccupied = lblTable != null && lblTable.ForeColor == Color.Red;

            if (isOccupied)
            {
                MessageBox.Show(
                    "Bàn này đang có khách!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            OpenMenuForTable(tableNumber);
        }

        private T FindControl<T>(string name) where T : Control
        {
            Control[] matches = flpTables.Controls.Find(name, true);
            return matches.Length > 0 ? matches[0] as T : null;
        }

        /// <summary>
        /// Mở giao diện chọn món và truyền tên bàn sang MenuForm.
        /// </summary>
        protected virtual void OpenMenuForTable(int tableNumber)
        {
            SelectedTableNumber = tableNumber;
            TableSelected?.Invoke(tableNumber);

            Label lblTable = FindControl<Label>($"lblTable{tableNumber}");
            string tableName = lblTable != null && !string.IsNullOrWhiteSpace(lblTable.Text)
                ? lblTable.Text.Trim()
                : $"Bàn {tableNumber:00}";

            using (MenuForm menuForm = new MenuForm(tableName))
            {
                menuForm.ShowDialog(this);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _placeholderTableImage?.Dispose();
            _placeholderTableImage = null;
            base.OnFormClosed(e);
        }
    }
}
