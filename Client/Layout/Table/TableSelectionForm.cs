using Client.Layout.Menu;
using Client.LayoutLogics.Table;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Client.Layout.Table
{
    public partial class TableSelectionForm : Form
    {
        private const int MaxMergeTables = 4;
        private const int MinMergeTables = 2;
        private const int GridColumns = 4;

        private static readonly Color DefaultTableCardBackColor = Color.FromArgb(255, 250, 242);
        private static readonly Color SelectedTableCardBackColor = Color.FromArgb(255, 238, 210);
        private static readonly Color DefaultMergeButtonBackColor = Color.FromArgb(122, 74, 42);

        private readonly List<int> _selectedMergeTables = new List<int>();
        private bool _isMergeMode;
        private Image _placeholderTableImage;

        /// <summary>
        /// Sự kiện phát ra khi người dùng chọn một bàn trống (truyền số bàn sang giao diện chọn món).
        /// </summary>
        public event Action<int> TableSelected;

        /// <summary>
        /// Số bàn vừa được chọn.
        /// </summary>
        public int SelectedTableNumber { get; private set; }


        private readonly TableLogic _tableLogic = new TableLogic();

        public TableSelectionForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            EnsureTableImages();

            // Khởi động TableLogic: tự xin SYNC bàn/khóa từ Server, nhận sự kiện realtime
            _tableLogic.Changed += OnTableLogicChanged;
            _tableLogic.LocksChanged += OnTableLocksChanged;
            _tableLogic.Start();
        }


        // Gọi từ luồng nền (RealtimeConnection) -> phải BeginInvoke trước khi đụng UI
        private void OnTableLogicChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(RefreshFromTableLogic);
        }

        private void OnTableLocksChanged()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(RefreshFromTableLogic);
        }

        // Đồng bộ trạng thái từng ô bàn trên sơ đồ theo dữ liệu thật từ Server
        private void RefreshFromTableLogic()
        {
            foreach (var card in _tableLogic.GetTableCards())
            {
                if (card.Id < 1 || card.Id > 12) continue;

                bool isOccupied = card.Status != TableStatus.Free || card.IsLocked;
                SetTableStatus(card.Id, isOccupied);
            }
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
                pnlCard.BackColor = DefaultTableCardBackColor;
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
            if (_isMergeMode)
            {
                HandleMergeTableClick(tableNumber, lblTable);
                return;
            }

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

        private void btnCheDoGop_Click(object sender, EventArgs e)
        {
            if (_isMergeMode)
            {
                ExitMergeMode(restoreSelectedToAvailable: true);
            }
            else
            {
                _isMergeMode = true;
                _selectedMergeTables.Clear();
                btnCheDoGop.Text = "Hủy gộp";
                btnCheDoGop.BackColor = Color.DarkOrange;
                UpdateMergeConfirmButton();
            }
        }

        private async void btnXacNhanGop_Click(object sender, EventArgs e)
        {
            if (_selectedMergeTables.Count < MinMergeTables || _selectedMergeTables.Count > MaxMergeTables)
                return;

            List<int> sortedTables = _selectedMergeTables.OrderBy(id => id).ToList();
            int target = sortedTables[0];
            string groupName = $"Bàn {string.Join(" + ", sortedTables.Select(id => $"{id:00}"))}";

            btnXacNhanGop.Enabled = false;
            try
            {
                foreach (int source in sortedTables.Skip(1))
                {
                    var (ok, error) = await _tableLogic.MergeAsync(source, target);
                    if (!ok)
                    {
                        MessageBox.Show($"Gộp bàn {source:00} vào {target:00} thất bại: {error}",
                            "Lỗi gộp bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ExitMergeMode(restoreSelectedToAvailable: true);
                        return;
                    }
                }
            }
            finally
            {
                btnXacNhanGop.Enabled = true;
            }

            foreach (int tableId in sortedTables)
                SetTableStatus(tableId, isOccupied: true);

            ExitMergeMode(restoreSelectedToAvailable: false);

            SelectedTableNumber = target;
            using (MenuForm menuForm = new MenuForm(target, groupName))
            {
                menuForm.ShowDialog(this);
            }
        }


        private void HandleMergeTableClick(int tableNumber, Label lblTable)
        {
            bool isOccupied = lblTable != null && lblTable.ForeColor == Color.Red;
            if (isOccupied)
            {
                MessageBox.Show(
                    "Bàn này đang có khách, không thể chọn để gộp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_selectedMergeTables.Contains(tableNumber))
            {
                if (!IsConnectedAfterRemoval(tableNumber))
                {
                    MessageBox.Show(
                        "Không thể bỏ chọn bàn này vì sẽ làm đứt chuỗi bàn liền kề!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _selectedMergeTables.Remove(tableNumber);
                SetTableMergeSelected(tableNumber, isSelected: false);
                UpdateMergeConfirmButton();
                return;
            }

            if (_selectedMergeTables.Count >= MaxMergeTables)
            {
                MessageBox.Show(
                    "Chỉ được chọn tối đa 4 bàn để gộp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_selectedMergeTables.Count > 0 && !IsAdjacentToAnySelected(tableNumber))
            {
                MessageBox.Show(
                    "Vui lòng chọn bàn liền kề với bàn đã chọn!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _selectedMergeTables.Add(tableNumber);
            SetTableMergeSelected(tableNumber, isSelected: true);
            UpdateMergeConfirmButton();
        }

        private bool IsAdjacentToAnySelected(int tableNumber)
        {
            foreach (int selectedId in _selectedMergeTables)
            {
                if (AreAdjacent(selectedId, tableNumber))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsConnectedAfterRemoval(int tableToRemove)
        {
            List<int> remaining = _selectedMergeTables.Where(id => id != tableToRemove).ToList();
            if (remaining.Count <= 1)
            {
                return true;
            }

            HashSet<int> visited = new HashSet<int>();
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(remaining[0]);
            visited.Add(remaining[0]);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                foreach (int candidate in remaining)
                {
                    if (!visited.Contains(candidate) && AreAdjacent(current, candidate))
                    {
                        visited.Add(candidate);
                        queue.Enqueue(candidate);
                    }
                }
            }

            return visited.Count == remaining.Count;
        }

        private static bool AreAdjacent(int id1, int id2)
        {
            int r1 = (id1 - 1) / GridColumns;
            int c1 = (id1 - 1) % GridColumns;
            int r2 = (id2 - 1) / GridColumns;
            int c2 = (id2 - 1) % GridColumns;
            return Math.Abs(r1 - r2) + Math.Abs(c1 - c2) == 1;
        }

        private void SetTableMergeSelected(int tableNumber, bool isSelected)
        {
            Panel pnlCard = FindControl<Panel>($"pnlTable{tableNumber}");
            Label lblTable = FindControl<Label>($"lblTable{tableNumber}");

            if (pnlCard != null)
            {
                pnlCard.BackColor = isSelected ? SelectedTableCardBackColor : DefaultTableCardBackColor;
            }

            if (lblTable != null)
            {
                lblTable.ForeColor = isSelected ? Color.Orange : Color.Green;
            }
        }

        private void ExitMergeMode(bool restoreSelectedToAvailable)
        {
            if (restoreSelectedToAvailable)
            {
                foreach (int tableId in _selectedMergeTables)
                {
                    SetTableMergeSelected(tableId, isSelected: false);
                }
            }

            _selectedMergeTables.Clear();
            _isMergeMode = false;
            btnCheDoGop.Text = "Gộp bàn";
            btnCheDoGop.BackColor = DefaultMergeButtonBackColor;
            UpdateMergeConfirmButton();
        }

        private void UpdateMergeConfirmButton()
        {
            btnXacNhanGop.Enabled = _selectedMergeTables.Count >= MinMergeTables
                && _selectedMergeTables.Count <= MaxMergeTables;
        }

        private T FindControl<T>(string name) where T : Control
        {
            Control[] matches = flpTables.Controls.Find(name, true);
            return matches.Length > 0 ? matches[0] as T : null;
        }


        // Mở giao diện chọn món và truyền tên bàn sang MenuForm.
        // Truyền TableId thật (= số bàn) sang MenuForm để OrderLogic biết gửi order cho bàn nào
        protected virtual void OpenMenuForTable(int tableNumber)
        {
            SelectedTableNumber = tableNumber;
            TableSelected?.Invoke(tableNumber);
            var order = _tableLogic.GetOpenOrderId(tableNumber);

            Label lblTable = FindControl<Label>($"lblTable{tableNumber}");
            string tableName = lblTable != null && !string.IsNullOrWhiteSpace(lblTable.Text)
                ? lblTable.Text.Trim()
                : $"Bàn {tableNumber:00}";

            using var menuForm = new MenuForm(tableNumber, tableName) { OrderId = order };
            {
                menuForm.ShowDialog(this);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _tableLogic.Changed -= OnTableLogicChanged;
            _tableLogic.LocksChanged -= OnTableLocksChanged;
            _tableLogic.Dispose();

            _placeholderTableImage?.Dispose();
            _placeholderTableImage = null;
            base.OnFormClosed(e);
        }
    }
}