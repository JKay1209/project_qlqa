namespace Client.Layout.Table;

partial class TableSelectionForm
{
    private readonly FlowLayoutPanel flpTables = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
    private readonly FlowLayoutPanel actions = new() { Dock = DockStyle.Top, Height = 60, Padding = new Padding(12, 10, 0, 0) };
    private readonly Label summary = new() { Dock = DockStyle.Top, Height = 52, TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(18, 0, 0, 0), BackColor = Color.FromArgb(83, 52, 34), ForeColor = Color.White };
    private readonly CheckedListBox details = new() { Dock = DockStyle.Fill, CheckOnClick = true, HorizontalScrollbar = true };

    private void InitializeComponent()
    {
        Text = "Sơ đồ bàn và hóa đơn";
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FloralWhite;
        ClientSize = new Size(1060, 650);
        MinimumSize = new Size(860, 540);
        var split = new SplitContainer { Dock = DockStyle.Fill, Size = ClientSize, SplitterDistance = 620 };
        split.Panel1.Controls.Add(flpTables);
        split.Panel2.Padding = new Padding(8);
        split.Panel2.Controls.Add(details);
        split.Panel2.Controls.Add(new Label { Text = "Món đã gửi • chọn dòng để xử lý", Dock = DockStyle.Top, Height = 34 });
        Controls.Add(split);
        Controls.Add(actions);
        Controls.Add(summary);
    }
}
