using Client.LayoutLogics.Kitchen;
using Shared.Enums;

namespace Client.Layout.Kitchen;

internal partial class KitchenCard : UserControl
{
    public KitchenLine Line { get; private set; } = null!;
    public event Action<ItemStatus>? StatusRequested;

    public KitchenCard()
    {
        InitializeComponent();
    }

    private void btnStart_Click(object? sender, EventArgs e) => StatusRequested?.Invoke(ItemStatus.Cooking);
    private void btnReady_Click(object? sender, EventArgs e) => StatusRequested?.Invoke(ItemStatus.Ready);
    private void btnCancel_Click(object? sender, EventArgs e) => StatusRequested?.Invoke(ItemStatus.Cancelled);

    public void Bind(KitchenTicket ticket, KitchenLine line)
    {
        Line = line;
        lblTable.Text = ticket.TableName;
        lblOrder.Text = $"#{ticket.OrderId}   •   {line.SentAtUtc.ToLocalTime():HH:mm}";
        lblDish.Text = $"{line.Quantity} × {line.Name}";
        lblNote.Text = string.IsNullOrWhiteSpace(line.Note) ? "" : $"Ghi chú: {line.Note}";
        lblStatus.Text = line.Status switch
        {
            ItemStatus.Cooking => "Đang nấu",
            ItemStatus.Ready => "Đã xong",
            _ => "Chờ nấu"
        };
        lblStatus.BackColor = line.Status switch
        {
            ItemStatus.Cooking => MenuStyle.Brown,
            ItemStatus.Ready => Color.SeaGreen,
            _ => MenuStyle.Beige
        };
        lblStatus.ForeColor = line.Status == ItemStatus.Pending ? MenuStyle.DarkBrown : Color.White;
        btnStart.Visible = line.Status == ItemStatus.Pending;
        if (line.Status == ItemStatus.Cooking) btnReady.Left = btnStart.Left;
        pnlActions.Visible = line.IsActive && KitchenLogic.CanOperate;
    }

    public void UpdateWait(WaitLevel level)
    {
        lblOrder.BackColor = level switch
        {
            WaitLevel.Late => Color.FromArgb(245, 183, 177),
            WaitLevel.Warning => Color.FromArgb(255, 226, 161),
            _ => pnlHeader.BackColor
        };
        lblOrder.ForeColor = level == WaitLevel.Late ? Color.FromArgb(120, 40, 31) : MenuStyle.Brown;
    }

    public void FitWidth(int width)
    {
        Width = width;
        lblDish.Height = lblDish.GetPreferredSize(new Size(lblDish.Width, 0)).Height;
        lblNote.Top = lblDish.Bottom + LogicalToDeviceUnits(4);
        lblNote.Height = lblNote.GetPreferredSize(new Size(lblNote.Width, 0)).Height;
        Height = lblNote.Bottom + LogicalToDeviceUnits(12) + (Line.IsActive && KitchenLogic.CanOperate ? pnlActions.Height : 0);
    }
}
