using Shared.DTOs.Payment;
using Shared.Enums;
using System.Drawing.Printing;

namespace Client.Helpers;

// Thông tin chỉ có lúc thanh toán: tiền khách đưa, tiền thối, thu ngân.
internal sealed record ReceiptExtras(string CashierName, decimal? CashTendered = null, decimal? Change = null);

// Bề rộng nội dung cố định ~7cm nên in khổ 80mm hay khổ A4 đều gọn; hóa đơn dài tự sang trang.
internal static class InvoicePrinter
{
    // Thong tin 
    public static string ShopName { get; set; } = "NHÀ HÀNG QLQA";
    public static string? ShopAddress { get; set; } = null;

    private const float ContentWidth = 270f;   // đơn vị 1/100 inch (~6,9 cm)

    // ---------------------------- API ------------------------------------ 
    // Mở hộp thoại chọn máy in rồi in. Trả false nếu người dùng bấm Hủy.
    public static bool PrintWithDialog(IWin32Window owner, InvoiceDto invoice, ReceiptExtras extras)
    {
        using var doc = CreateDocument(invoice, extras);
        using var dialog = new PrintDialog { Document = doc, UseEXDialog = true };
        if (dialog.ShowDialog(owner) != DialogResult.OK) return false;

        doc.Print();
        return true;
    }

    // In thẳng ra máy in mặc định
    public static void PrintToDefaultPrinter(InvoiceDto invoice, ReceiptExtras extras)
    {
        using var doc = CreateDocument(invoice, extras);
        if (!doc.PrinterSettings.IsValid)
            throw new InvalidPrinterException(doc.PrinterSettings);

        doc.Print();
    }

    public static void Preview(IWin32Window owner, InvoiceDto invoice, ReceiptExtras extras)
    {
        using var doc = CreateDocument(invoice, extras);
        using var preview = new PrintPreviewDialog { Document = doc, Width = 520, Height = 760, StartPosition = FormStartPosition.CenterParent };
        preview.ShowDialog(owner);
    }

    // ------------------------------ Layout ---------------------------------- 
    private static PrintDocument CreateDocument(InvoiceDto invoice, ReceiptExtras extras)
    {
        var rows = BuildRows(invoice, extras);
        int next = 0;   // dòng đầu tiên của trang kế tiếp

        var doc = new PrintDocument { DocumentName = $"Hoa don #{invoice.OrderId}" };
        doc.DefaultPageSettings.Margins = new Margins(20, 20, 20, 20);
        doc.PrintPage += (_, e) =>
        {
            var g = e.Graphics!;
            float x = e.MarginBounds.Left;
            float width = Math.Min(ContentWidth, e.MarginBounds.Width);
            float y = e.MarginBounds.Top;

            while (next < rows.Count)
            {
                var row = rows[next];
                float height = row.Measure(g, width);
                if (y + height > e.MarginBounds.Bottom && y > e.MarginBounds.Top)
                {
                    e.HasMorePages = true;   // hết chỗ: phần còn lại in sang trang sau
                    return;
                }

                row.Draw(g, x, y, width);
                y += height;
                next++;
            }
            e.HasMorePages = false;
        };
        return doc;
    }

    private static List<Row> BuildRows(InvoiceDto inv, ReceiptExtras ex)
    {
        var rows = new List<Row>();
        var title = new Font("Segoe UI", 13f, FontStyle.Bold);
        var bold = new Font("Segoe UI", 9f, FontStyle.Bold);
        var normal = new Font("Segoe UI", 9f);
        var small = new Font("Segoe UI", 8f);
        var total = new Font("Segoe UI", 11f, FontStyle.Bold);

        rows.Add(Row.Center(InvoicePrinter.ShopName, title));
        if (!string.IsNullOrWhiteSpace(ShopAddress)) rows.Add(Row.Center(ShopAddress!, small));
        rows.Add(Row.Space(4));
        rows.Add(Row.Center(inv.Status == OrderStatus.Paid ? "HÓA ĐƠN THANH TOÁN" : "PHIẾU TẠM TÍNH", bold));
        rows.Add(Row.Space(4));

        DateTime time = (inv.PaidAt ?? DateTime.UtcNow).ToLocalTime();
        rows.Add(Row.Pair("Số hóa đơn:", $"#{inv.OrderId}", normal));
        rows.Add(Row.Pair("Bàn:", inv.TableName, normal));
        rows.Add(Row.Pair("Ngày:", time.ToString("dd/MM/yyyy HH:mm"), normal));
        rows.Add(Row.Pair("Thu ngân:", ex.CashierName, normal));
        rows.Add(Row.Line());

        foreach (var l in inv.Lines)
        {
            rows.Add(Row.Left(l.Name, bold));
            if (!string.IsNullOrWhiteSpace(l.Note)) rows.Add(Row.Left($"  ({l.Note})", small));
            rows.Add(Row.Pair($"  {l.Quantity} x {MoneyFormat.Number(l.UnitPrice)}", MoneyFormat.Number(l.LineTotal), normal));
        }

        rows.Add(Row.Line());
        rows.Add(Row.Pair("TỔNG CỘNG", MoneyFormat.Vnd(inv.Total), total));
        rows.Add(Row.Pair("Hình thức:", MethodName(inv.Method), normal));

        if (inv.Method == PaymentMethod.Cash && ex.CashTendered is { } tendered)
        {
            rows.Add(Row.Pair("Khách đưa:", MoneyFormat.Vnd(tendered), normal));
            rows.Add(Row.Pair("Tiền thối:", MoneyFormat.Vnd(ex.Change ?? 0), normal));
        }

        rows.Add(Row.Line());
        rows.Add(Row.Center("Cảm ơn quý khách, hẹn gặp lại!", normal));
        rows.Add(Row.Space(10));
        return rows;
    }

    private static string MethodName(PaymentMethod? m) => m switch
    {
        PaymentMethod.Cash => "Tiền mặt",
        PaymentMethod.Transfer => "Chuyển khoản (VietQR)",
        PaymentMethod.Card => "Thẻ",
        _ => "Chưa thanh toán"
    };

    // ----------------------------- Mỗi dòng trên hóa đơn ----------------------------------- 
    private sealed class Row
    {
        private enum Kind { Left, Center, Pair, Line, Space }

        private Kind _kind;
        private string _left = "";
        private string _right = "";
        private Font _font = SystemFonts.DefaultFont;
        private float _space;

        public static Row Left(string text, Font font) => new() { _kind = Kind.Left, _left = text, _font = font };
        public static Row Center(string text, Font font) => new() { _kind = Kind.Center, _left = text, _font = font };
        public static Row Pair(string left, string right, Font font) => new() { _kind = Kind.Pair, _left = left, _right = right, _font = font };
        public static Row Line() => new() { _kind = Kind.Line, _space = 8 };
        public static Row Space(float h) => new() { _kind = Kind.Space, _space = h };

        public float Measure(Graphics g, float width)
        {
            switch (_kind)
            {
                case Kind.Line:
                case Kind.Space:
                    return _space;
                case Kind.Pair:
                    {
                        float rightW = g.MeasureString(_right, _font).Width;
                        float leftW = Math.Max(20f, width - rightW - 4f);
                        return Math.Max(g.MeasureString(_left, _font, (int)leftW).Height, _font.GetHeight(g)) + 2f;
                    }
                default:
                    return g.MeasureString(_left, _font, (int)width).Height + 2f;
            }
        }

        public void Draw(Graphics g, float x, float y, float width)
        {
            switch (_kind)
            {
                case Kind.Line:
                    using (var pen = new Pen(Color.Black) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                        g.DrawLine(pen, x, y + _space / 2, x + width, y + _space / 2);
                    break;

                case Kind.Space:
                    break;

                case Kind.Center:
                    {
                        using var fmt = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(_left, _font, Brushes.Black, new RectangleF(x, y, width, Measure(g, width)), fmt);
                        break;
                    }

                case Kind.Pair:
                    {
                        float rightW = g.MeasureString(_right, _font).Width;
                        float leftW = Math.Max(20f, width - rightW - 4f);
                        g.DrawString(_left, _font, Brushes.Black, new RectangleF(x, y, leftW, Measure(g, width)));
                        using var fmt = new StringFormat { Alignment = StringAlignment.Far };
                        g.DrawString(_right, _font, Brushes.Black, new RectangleF(x + width - rightW - 4f, y, rightW + 4f, Measure(g, width)), fmt);
                        break;
                    }

                default:
                    g.DrawString(_left, _font, Brushes.Black, new RectangleF(x, y, width, Measure(g, width)));
                    break;
            }
        }
    }
}