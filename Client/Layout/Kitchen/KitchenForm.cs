using Client.LayoutLogics.Kitchen;
using Client.Network.Socket;
using Shared.Enums;

namespace Client.Layout.Kitchen;

public partial class KitchenForm : Form
{
    private readonly KitchenLogic _logic = new();
    private readonly FlowLayoutPanel _list = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(14) };

    public KitchenForm()
    {
        InitializeComponent();
        Text = "Bếp • Phiếu gọi món";
        ClientSize = new Size(970, 630);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FloralWhite;
        Controls.Add(_list);
        Shown += (_, _) => { _logic.Changed += Changed; _logic.Start(); Render(); };
        FormClosed += (_, _) => { _logic.Changed -= Changed; _logic.Dispose(); };
    }

    private void Changed()
    {
        if (!IsDisposed && IsHandleCreated) BeginInvoke(Render);
    }

    private void Render()
    {
        if (IsDisposed) return;
        _list.SuspendLayout();
        while (_list.Controls.Count > 0) _list.Controls[0].Dispose();
        foreach (var ticket in _logic.GetTickets())
        foreach (var line in ticket.Lines)
        {
            var row = new FlowLayoutPanel { Width = 435, Height = 137, Padding = new Padding(10),
                BackColor = line.Status == ItemStatus.Ready ? Color.Honeydew : Color.White, Margin = new Padding(8) };
            row.Controls.Add(new Label { Width = 405, Height = 66, Font = new Font("Segoe UI", 10),
                Text = $"{ticket.TableName}   •   #{ticket.OrderId}   •   {line.SentAtUtc.ToLocalTime():HH:mm}   •   {line.Status}\n{line.Quantity} × {line.Name}\n{line.Note}" });
            void Add(string title, ItemStatus status)
            {
                var button = new Button { Text = title, Width = 122, Height = 34 };
                button.Click += async (_, _) =>
                {
                    if (status == ItemStatus.Cancelled && MessageBox.Show("Hủy dòng món này?", "Bếp", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                    row.Enabled = false;
                    try
                    {
                        var result = await SocketManager.Realtime.ChangeItemStatusAsync(ticket.OrderId, line.MenuItemId, status, detailId: line.DetailId);
                        if (!result.Ok) MessageBox.Show(result.Error);
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                    finally { if (!row.IsDisposed) row.Enabled = true; }
                };
                row.Controls.Add(button);
            }
            if (line.Status == ItemStatus.Pending) Add("Bắt đầu nấu", ItemStatus.Cooking);
            if (line.IsActive) { Add("Đã xong", ItemStatus.Ready); Add("Hủy món", ItemStatus.Cancelled); }
            _list.Controls.Add(row);
        }
        if (_list.Controls.Count == 0) _list.Controls.Add(new Label { Text = "Chưa có món cần xử lý", AutoSize = true });
        _list.ResumeLayout();
    }
}
