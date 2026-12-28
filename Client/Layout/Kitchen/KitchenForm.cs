using Client.LayoutLogics.Kitchen;
using Shared.Enums;
using System.Media;

namespace Client.Layout.Kitchen;

public partial class KitchenForm : Form
{
    private readonly KitchenLogic _logic = new();
    private readonly HashSet<int> _pending = [];
    private readonly System.Windows.Forms.Timer _waitTimer = new() { Interval = 1000 };
    private SynchronizationContext? _ui;
    private ItemStatus? _filter;

    public KitchenForm()
    {
        InitializeComponent();
    }

    private void KitchenForm_Shown(object? sender, EventArgs e)
    {
        _ui = SynchronizationContext.Current;
        _logic.Changed += Changed;
        _logic.NewOrderArrived += OnNewOrder;
        _logic.Start();
        _waitTimer.Tick += UpdateWaitLevels;
        _waitTimer.Start();
        Render();
    }

    private void KitchenForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _ui = null;
        _waitTimer.Dispose();
        _logic.Changed -= Changed;
        _logic.NewOrderArrived -= OnNewOrder;
        _logic.Dispose();
    }

    private void btnAll_Click(object? sender, EventArgs e) => Filter(btnAll, null);
    private void btnPending_Click(object? sender, EventArgs e) => Filter(btnPending, ItemStatus.Pending);
    private void btnCooking_Click(object? sender, EventArgs e) => Filter(btnCooking, ItemStatus.Cooking);
    private void btnReady_Click(object? sender, EventArgs e) => Filter(btnReady, ItemStatus.Ready);
    private void flpTickets_SizeChanged(object? sender, EventArgs e) => SizeCards();

    private void OnNewOrder(int orderId)
    {
        _ui?.Post(_ => { if (_ui != null) SystemSounds.Asterisk.Play(); }, null);
    }

    private void UpdateWaitLevels(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;
        foreach (KitchenCard card in flpTickets.Controls)
            card.UpdateWait(_logic.LevelOf(card.Line, now));
    }

    private void Filter(Button selected, ItemStatus? status)
    {
        MenuStyle.SelectButton(selected, btnAll, btnPending, btnCooking, btnReady);
        _filter = status;
        flpTickets.AutoScrollPosition = Point.Empty;
        Render();
    }

    private void Changed()
    {
        _ui?.Post(_ => Render(), null);
    }

    private void Render()
    {
        if (_ui == null || IsDisposed || Disposing) return;
        var tickets = _logic.GetTickets();
        var lines = tickets.SelectMany(t => t.Lines).ToList();
        btnAll.Text = $"Tất cả ({lines.Count})";
        btnPending.Text = $"Chờ nấu ({lines.Count(l => l.Status == ItemStatus.Pending)})";
        btnCooking.Text = $"Đang nấu ({lines.Count(l => l.Status == ItemStatus.Cooking)})";
        btnReady.Text = $"Đã xong ({lines.Count(l => l.Status == ItemStatus.Ready)})";

        int scroll = -flpTickets.AutoScrollPosition.Y;
        flpTickets.SuspendLayout();
        while (flpTickets.Controls.Count > 0) flpTickets.Controls[0].Dispose();
        foreach (var ticket in tickets)
        foreach (var line in ticket.Lines)
        {
            if (_filter.HasValue && line.Status != _filter) continue;
            var card = new KitchenCard();
            card.Bind(ticket, line);
            card.Enabled = !_pending.Contains(line.DetailId);
            card.UpdateWait(_logic.LevelOf(line, DateTime.UtcNow));
            card.StatusRequested += async status => await ChangeStatusAsync(card, ticket, line, status);
            flpTickets.Controls.Add(card);
        }
        lblEmpty.Text = _filter switch
        {
            ItemStatus.Pending => "Không có món chờ nấu",
            ItemStatus.Cooking => "Không có món đang nấu",
            ItemStatus.Ready => "Chưa có món nào nấu xong",
            _ => "Chưa có món cần xử lý"
        };
        bool empty = flpTickets.Controls.Count == 0;
        flpTickets.Visible = !empty;
        lblEmpty.Visible = empty;
        SizeCards();
        flpTickets.ResumeLayout();
        flpTickets.AutoScrollPosition = new Point(0, scroll);
    }

    private void SizeCards()
    {
        int available = flpTickets.Width - SystemInformation.VerticalScrollBarWidth;
        int columns = Math.Max(1, available / LogicalToDeviceUnits(426));
        flpTickets.SuspendLayout();
        foreach (var row in flpTickets.Controls.Cast<KitchenCard>().Chunk(columns))
        {
            foreach (var card in row)
                card.FitWidth(available / columns - card.Margin.Horizontal);
            int height = row.Max(card => card.Height);
            foreach (var card in row)
                card.Height = height;
        }
        flpTickets.ResumeLayout();
    }

    private async Task ChangeStatusAsync(KitchenCard card, KitchenTicket ticket, KitchenLine line, ItemStatus status)
    {
        if (status == ItemStatus.Cancelled && MessageBox.Show(this,
            $"Hủy {line.Quantity} × {line.Name} của {ticket.TableName}?", "Bếp",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (card.IsDisposed || !_pending.Add(line.DetailId)) return;

        card.Enabled = false;
        try
        {
            var result = await (status switch
            {
                ItemStatus.Cooking => _logic.StartCookingAsync(ticket.OrderId, line.MenuItemId, detailId: line.DetailId),
                ItemStatus.Ready => _logic.MarkReadyAsync(ticket.OrderId, line.MenuItemId, detailId: line.DetailId),
                ItemStatus.Cancelled => _logic.CancelItemAsync(ticket.OrderId, line.MenuItemId, detailId: line.DetailId),
                _ => throw new ArgumentOutOfRangeException(nameof(status))
            });
            if (!result.Ok && _ui != null)
                MessageBox.Show(this, result.Error);
        }
        catch (Exception ex)
        {
            if (_ui != null) MessageBox.Show(this, ex.Message);
        }
        finally
        {
            _pending.Remove(line.DetailId);
            // Thẻ có thể đã được tạo lại khi đổi bộ lọc hoặc nhận sự kiện khác.
            if (!IsDisposed)
                foreach (KitchenCard current in flpTickets.Controls)
                    if (current.Line.DetailId == line.DetailId) current.Enabled = true;
        }
    }
}
