using System.Globalization;

namespace Client.Helpers;

// Định dạng tiền Việt: 150.000 đ (dấu chấm ngăn cách hàng nghìn).
internal static class MoneyFormat
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public static string Vnd(decimal amount) => amount.ToString("N0", Vi) + " đ";

    public static string Number(decimal amount) => amount.ToString("N0", Vi);

    // 184,2 tr (triệu đồng, 1 chữ số thập phân)
    public static string Million(decimal amount) => (amount / 1_000_000m).ToString("N1", Vi) + " tr";
}