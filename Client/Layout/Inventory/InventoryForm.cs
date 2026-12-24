using Client.Helpers;
using Client.LayoutLogics.Inventory;
using Shared.DTOs.Inventory;
using System.Media;

namespace Client.Layout.Inventory
{
    public partial class InventoryForm : Form
    {
        private readonly InventoryLogic _logic = new();
        private readonly CancellationTokenSource _cts = new();
        private int _editingIngredientId;   // 0 = đang thêm mới
        private int _editingSupplierId;

        public InventoryForm()
        {
            InitializeComponent();

            // Bếp chỉ được xuất kho, không sửa danh mục
            pnlIngEdit.Visible = pnlSupEdit.Visible = InventoryLogic.CanManage;
            cmbType.DataSource = InventoryLogic.MoveTypes.ToList();

            dgvStock.DataBindingComplete += (_, _) => PaintLowRows();
            dgvStock.SelectionChanged += (_, _) => FillIngredientEditor();
            dgvSuppliers.SelectionChanged += (_, _) => FillSupplierEditor();

            btnRefresh.Click += async (_, _) => await LoadAsync();
            btnMove.Click += async (_, _) => await MoveAsync();
            btnSaveIngredient.Click += async (_, _) => await SaveIngredientAsync();
            btnNewIngredient.Click += (_, _) => ClearIngredientEditor();
            btnDeleteIngredient.Click += async (_, _) => await DeleteIngredientAsync();
            btnSaveSupplier.Click += async (_, _) => await SaveSupplierAsync();
            btnNewSupplier.Click += (_, _) => ClearSupplierEditor();

            _logic.Alerted += OnAlert;
            _logic.Start();
            Shown += async (_, _) => await LoadAsync();   // Shown không chạy ở chế độ Designer
            FormClosed += (_, _) => { _cts.Cancel(); _logic.Dispose(); };
        }

        // ===================== Tải + hiển thị =====================
        private async Task LoadAsync()
        {
            SetBusy(true);
            try
            {
                var (ok, data, error) = await _logic.LoadAsync(_cts.Token);
                if (IsDisposed) return;                  // form đã đóng trong lúc chờ
                if (!ok) { MessageBox.Show(error, "Kho nguyên liệu"); return; }
                Bind(data!);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }

        private void Bind(InventoryScreenData data)
        {
            lblSummary.Text = data.Summary;
            dgvStock.DataSource = data.Ingredients;
            dgvSuppliers.DataSource = data.Suppliers;
            dgvMovements.DataSource = data.Movements;
            BindOptions(cmbIngredient, data.IngredientOptions);
            BindOptions(cmbMoveSupplier, data.SupplierOptions);
            BindOptions(cmbIngSupplier, data.SupplierOptions.ToList());
            FillIngredientEditor();
            InventoryChartHelper.Draw(plotStock, data.Chart);
        }

        // Nạp lại ComboBox nhưng giữ lựa chọn cũ
        private static void BindOptions(ComboBox box, List<Option> items)
        {
            int? keep = (box.SelectedItem as Option)?.Id;
            box.DataSource = items;
            box.SelectedItem = items.FirstOrDefault(o => o.Id == keep) ?? items.FirstOrDefault();
        }

        // Dòng thiếu hàng tô đỏ nhạt
        private void PaintLowRows()
        {
            foreach (DataGridViewRow row in dgvStock.Rows)
                if (row.DataBoundItem is IngredientRow { IsLow: true })
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
        }

        // ===================== Cảnh báo realtime (gọi từ luồng nền) =====================
        private void OnAlert(InventoryAlertEvent e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(async () =>
            {
                lblAlert.Text = InventoryLogic.AlertText(e);
                SystemSounds.Exclamation.Play();
                await LoadAsync();               // vẽ lại bảng và biểu đồ
            });
        }

        // ===================== Nhập / xuất =====================
        private async Task MoveAsync()
        {
            if (cmbIngredient.SelectedItem is not Option ing || cmbType.SelectedItem is not TypeOption type)
            {
                MessageBox.Show("Hãy chọn nguyên liệu và loại giao dịch.", "Kho nguyên liệu");
                return;
            }

            int? supplier = cmbMoveSupplier.SelectedItem is Option { Id: > 0 } s ? s.Id : null;
            decimal? cost = nudCost.Value > 0 ? nudCost.Value : null;

            SetBusy(true);
            try
            {
                var (ok, error) = await _logic.MoveAsync(
                    ing.Id, type.Value, nudQty.Value, cost, supplier, txtNote.Text, _cts.Token);
                if (IsDisposed) return;
                if (!ok) { MessageBox.Show(error, "Kho nguyên liệu"); return; }

                nudQty.Value = 0; nudCost.Value = 0; txtNote.Clear();
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
            await LoadAsync();
        }

        // ===================== Nguyên liệu =====================
        private void FillIngredientEditor()
        {
            if (dgvStock.CurrentRow?.DataBoundItem is not IngredientRow r) return;
            _editingIngredientId = r.Id;
            txtIngName.Text = r.Name;
            txtIngUnit.Text = r.Unit;
            nudIngMin.Value = Math.Min(r.MinValue, nudIngMin.Maximum);
            cmbIngSupplier.SelectedItem = (cmbIngSupplier.DataSource as List<Option>)?
                .FirstOrDefault(o => o.Id == (r.SupplierId ?? 0));
        }

        private void ClearIngredientEditor()
        {
            _editingIngredientId = 0;
            txtIngName.Clear(); txtIngUnit.Clear(); nudIngMin.Value = 0;
            if (cmbIngSupplier.Items.Count > 0) cmbIngSupplier.SelectedIndex = 0;
            txtIngName.Focus();
        }

        private async Task SaveIngredientAsync()
        {
            int? supplier = cmbIngSupplier.SelectedItem is Option { Id: > 0 } s ? s.Id : null;
            var (ok, error) = await _logic.SaveIngredientAsync(
                _editingIngredientId, txtIngName.Text, txtIngUnit.Text, nudIngMin.Value, supplier, _cts.Token);
            if (IsDisposed) return;
            if (!ok) { MessageBox.Show(error, "Kho nguyên liệu"); return; }

            ClearIngredientEditor();
            await LoadAsync();
        }

        private async Task DeleteIngredientAsync()
        {
            if (_editingIngredientId == 0) return;
            if (MessageBox.Show($"Ẩn nguyên liệu '{txtIngName.Text}'? Lịch sử nhập/xuất vẫn được giữ.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var (ok, error) = await _logic.DeleteIngredientAsync(_editingIngredientId, _cts.Token);
            if (IsDisposed) return;
            if (!ok) { MessageBox.Show(error, "Kho nguyên liệu"); return; }

            ClearIngredientEditor();
            await LoadAsync();
        }

        // ===================== Nhà cung cấp =====================
        private void FillSupplierEditor()
        {
            if (dgvSuppliers.CurrentRow?.DataBoundItem is not SupplierRow r) return;
            _editingSupplierId = r.Id;
            txtSupName.Text = r.Name;
            txtSupPhone.Text = r.Phone;
            txtSupAddress.Text = r.Address;
        }

        private void ClearSupplierEditor()
        {
            _editingSupplierId = 0;
            txtSupName.Clear(); txtSupPhone.Clear(); txtSupAddress.Clear();
            txtSupName.Focus();
        }

        private async Task SaveSupplierAsync()
        {
            var (ok, error) = await _logic.SaveSupplierAsync(
                _editingSupplierId, txtSupName.Text, txtSupPhone.Text, txtSupAddress.Text, _cts.Token);
            if (IsDisposed) return;
            if (!ok) { MessageBox.Show(error, "Kho nguyên liệu"); return; }

            ClearSupplierEditor();
            await LoadAsync();
        }

        private void SetBusy(bool busy)
        {
            btnRefresh.Enabled = btnMove.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}
