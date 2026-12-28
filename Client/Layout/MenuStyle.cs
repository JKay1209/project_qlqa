namespace Client.Layout;

internal static class MenuStyle
{
    public static readonly Color Brown = Color.FromArgb(122, 74, 42);
    public static readonly Color DarkBrown = Color.FromArgb(82, 46, 24);
    public static readonly Color Beige = Color.FromArgb(230, 224, 218);

    public static void SelectButton(Button selected, params Button[] buttons)
    {
        foreach (var button in buttons)
        {
            button.BackColor = button == selected ? Brown : Beige;
            button.ForeColor = button == selected ? Color.White : DarkBrown;
        }
    }
}
