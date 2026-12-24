using Client.Layout.Menu;
using Client.Layout.Payment;
using Client.LayoutLogics.Order;
using Client.LayoutLogics.Payment;
using Client.LayoutLogics.Table;
using Client.Network.Socket;
using Client.Security;
using Shared.Enums;

namespace Client.Layout.Table;

public partial class TableSelectionForm : Form
{
    private readonly TableLogic _tables = new();
    private int _selected;
    private bool _busy;
    private TableCardInfo? Current => _tables.GetTableCards().FirstOrDefault(c => c.Id == _selected);

    public TableSelectionForm()
    {
        InitializeComponent();
        Shown += (_, _) =>
        {
            _tables.Changed += Changed;
            _tables.LocksChanged += Changed;
            _tables.Start();
            Render();
        };
        FormClosed += (_, _) => _tables.Dispose();
    }

    private void Changed()
    {
        if (IsHandleCreated && !IsDisposed) BeginInvoke(Render);
    }

    private static string State(TableStatus status) => status switch
    {
        TableStatus.Occupied => "Có khách", TableStatus.Free => "Trống",
        TableStatus.Reserved => "Đặt trước", TableStatus.WaitingPayment => "Chờ thu tiền",
        _ => status.ToString()
    };

    private void Render()
    {
        if (IsDisposed || _busy) return;
        var cards = _tables.GetTableCards();
        var selectedIds = details.CheckedIndices.Cast<int>().Select(i => _display[i].DetailId).ToHashSet();
        flpTables.SuspendLayout();
        while (flpTables.Controls.Count > 0) flpTables.Controls[0].Dispose();
        foreach (var card in cards)
        {
            var button = new Button
            {
                Size = new Size(170, 108), Margin = new Padding(6), FlatStyle = FlatStyle.Flat,
                BackColor = card.Id == _selected ? Color.DarkSlateGray :
                    card.Status == TableStatus.Free ? Color.Honeydew : Color.PeachPuff,
                ForeColor = card.Id == _selected ? Color.White : Color.FromArgb(73, 52, 42),
                Text = $"{card.Name}  ·  {card.Seats} chỗ\n{(card.IsLocked ? "Đang khóa" : State(card.Status))}\n{card.OpenTotal:N0} đ"
            };
            button.Click += (_, _) => { _selected = card.Id; Render(); };
            flpTables.Controls.Add(button);
        }
        flpTables.ResumeLayout();
        details.Items.Clear();
        _display = _tables.GetSplittableLines(_selected);
        foreach (var line in _display)
            details.Items.Add($"{line.Quantity} × {line.Name}   {line.LineTotal:N0} đ   {line.Status} {line.Note}", selectedIds.Contains(line.DetailId));

        while (actions.Controls.Count > 0) actions.Controls[0].Dispose();
        Add("Tải lại", async () => { await SocketManager.Realtime.RequestSyncAsync(); });
        var c = Current;
        summary.Text = c == null ? "Chọn một bàn để gọi món hoặc xem hóa đơn" :
            $"{c.Name}   /   {State(c.Status)}   /   {c.OpenTotal:N0} đ" + (c.IsLocked ? "   •   Đang khóa" : "");
        if (c == null || c.IsLocked) return;
        if (OrderLogic.CanSubmit && c.Status is TableStatus.Free or TableStatus.Occupied)
            Add("Gọi món", () =>
            {
                using var menu = new MenuForm(c.Id, c.Name, c.OpenOrderId);
                menu.ShowDialog(this);
                return Task.CompletedTask;
            });
        void Set(string title, TableStatus state) => Add(title, async () =>
            ShowError(await SocketManager.Realtime.ChangeTableStatusAsync(c.Id, state)));
        if (c.Status == TableStatus.Free) Set("Đặt bàn", TableStatus.Reserved);
        if (c.Status == TableStatus.Reserved)
        {
            Set("Nhận bàn", TableStatus.Occupied);
            Set("Bỏ đặt", TableStatus.Free);
        }
        if (c.Status == TableStatus.WaitingPayment) Set("Mở lại", TableStatus.Occupied);
        if (c.OpenOrderId is not int orderId)
        {
            if (c.Status == TableStatus.Occupied) Set("Trả bàn", TableStatus.Free);
            return;
        }
        if (PaymentLogic.CanPay(SessionManager.Role))
            Add("Thanh toán", () =>
            {
                using var payment = new PaymentForm(orderId);
                if (payment.ShowDialog(this) == DialogResult.OK && payment.Result is { } result)
                    MessageBox.Show($"Đã thanh toán. Tiền thối {result.Change:N0} đ.");
                return Task.CompletedTask;
            });
        if (OrderLogic.CanSubmit)
        {
            Add("Đã phục vụ", () => ChangeLine(orderId, ItemStatus.Served));
            Add("Hủy món", () => ChangeLine(orderId, ItemStatus.Cancelled));
        }
        if (c.Status == TableStatus.Occupied)
        {
            Set("Chờ thu", TableStatus.WaitingPayment);
            Add("Gộp / chuyển", () => Transfer(c, false));
            Add("Tách món", () => Transfer(c, true));
        }
    }

    private IReadOnlyList<TableOrderLine> _display = [];
    private TableOrderLine[] CheckedLines() => details.CheckedIndices.Cast<int>().Select(i => _display[i]).ToArray();

    private async Task ChangeLine(int order, ItemStatus status)
    {
        var lines = CheckedLines();
        if (lines.Length != 1) { MessageBox.Show("Chọn đúng một dòng món."); return; }
        var line = lines[0];
        if (status == ItemStatus.Cancelled && MessageBox.Show($"Hủy {line.Quantity} × {line.Name}?", "Hủy món",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        ShowError(await SocketManager.Realtime.ChangeItemStatusAsync(order, line.MenuItemId, status, detailId: line.DetailId));
    }

    private async Task Transfer(TableCardInfo source, bool split)
    {
        var ids = CheckedLines().Select(l => l.DetailId).ToArray();
        if (split && ids.Length == 0) { MessageBox.Show("Chọn món cần tách."); return; }
        var targets = _tables.GetTableCards().Where(t => t.Id != source.Id && !t.IsLocked &&
            (t.Status == TableStatus.Free || (!split && t.Status == TableStatus.Occupied))).ToList();
        if (targets.Count == 0) { MessageBox.Show("Không có bàn đích phù hợp."); return; }
        using var dialog = new Form { Text = split ? "Tách món sang bàn trống" : "Chuyển toàn bộ đơn và trả bàn nguồn",
            StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(400, 125) };
        var target = new ComboBox { Left = 20, Top = 18, Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var t in targets) target.Items.Add($"{source.Name} → {t.Name} ({State(t.Status)})");
        target.SelectedIndex = 0;
        dialog.Controls.AddRange([target, new Button { Text = "Xác nhận", Left = 245, Top = 66, Width = 125, Height = 36, DialogResult = DialogResult.OK }]);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        int destination = targets[target.SelectedIndex].Id;
        var result = split ? await _tables.SplitAsync(source.Id, destination, ids) : await _tables.MergeAsync(source.Id, destination);
        if (result.Ok) _selected = destination;
        ShowError(result);
    }

    private static void ShowError((bool Ok, string? Error) result)
    {
        if (!result.Ok) MessageBox.Show(result.Error ?? "Thao tác thất bại.");
    }

    private void Add(string title, Func<Task> action)
    {
        var button = new Button { Text = title, AutoSize = true, Height = 34, BackColor = Color.White };
        button.Click += async (_, _) =>
        {
            if (_busy) return;
            _busy = true;
            actions.Enabled = flpTables.Enabled = false;
            try { await action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                _busy = false;
                if (!IsDisposed) { actions.Enabled = flpTables.Enabled = true; Render(); }
            }
        };
        actions.Controls.Add(button);
    }
}
