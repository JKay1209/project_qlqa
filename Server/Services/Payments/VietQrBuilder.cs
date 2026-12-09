using System.Globalization;
using System.Text;

namespace Server.Services.Payment;

// Tạo chuỗi VietQR (chuẩn EMVCo QR của NAPAS 247, chuyển nhanh tới số tài khoản).
// Mọi app ngân hàng ở Việt Nam quét được chuỗi này.
//
// Cấu trúc: mỗi trường = ID (2 ký tự) + độ dài (2 chữ số) + giá trị.
//   00 phiên bản | 01 "12" (QR động, có số tiền)
//   38 thông tin NAPAS: 00 GUID "A000000727" | 01 [00 BIN ngân hàng | 01 số tài khoản] | 02 "QRIBFTTA"
//   53 tiền tệ "704" (VND) | 54 số tiền | 58 quốc gia "VN"
//   62 thông tin thêm: 08 nội dung chuyển khoản
//   63 CRC16-CCITT-FALSE của toàn bộ chuỗi phía trước (gồm cả "6304")
public static class VietQrBuilder
{
    public const int MaxContentLength = 25;   

    public static string Build(string bankBin, string accountNo, decimal amount, string content)
    {
        bankBin = bankBin.Trim();
        accountNo = accountNo.Trim();

        if (bankBin.Length != 6 || !bankBin.All(char.IsAsciiDigit))
            throw new ArgumentException("Mã BIN ngân hàng phải gồm 6 chữ số.", nameof(bankBin));
        if (accountNo.Length is 0 or > 19 || !accountNo.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("Số tài khoản không hợp lệ (tối đa 19 ký tự chữ/số).", nameof(accountNo));

        long vnd = ToVnd(amount);
        if (vnd <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Số tiền phải lớn hơn 0.");

        string bank = Field("00", bankBin) + Field("01", accountNo);
        string napas = Field("00", "A000000727") + Field("01", bank) + Field("02", "QRIBFTTA");

        string payload =
            Field("00", "01") +
            Field("01", "12") +
            Field("38", napas) +
            Field("53", "704") +
            Field("54", vnd.ToString(CultureInfo.InvariantCulture)) +
            Field("58", "VN") +
            Field("62", Field("08", SanitizeContent(content))) +
            "6304";

        return payload + Crc16(payload);
    }

    // làm tròn về số nguyên.
    public static long ToVnd(decimal amount)
        => (long)decimal.Round(amount, 0, MidpointRounding.AwayFromZero);

    // Bỏ dấu tiếng Việt, chỉ giữ chữ/số/khoảng trắng
    public static string SanitizeContent(string content)
    {
        var sb = new StringBuilder();
        foreach (char c in content.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsAsciiLetterOrDigit(c) || c == ' ') sb.Append(c);
        }

        string result = sb.ToString().Trim();
        return result.Length > MaxContentLength ? result[..MaxContentLength].TrimEnd() : result;
    }

    private static string Field(string id, string value)
        => $"{id}{value.Length:D2}{value}";

    // CRC16-CCITT-FALSE: poly 0x1021, init 0xFFFF, không đảo bit. Kiểm tra: "123456789" -> 29B1.
    public static string Crc16(string text)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in Encoding.ASCII.GetBytes(text))
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
        }
        return crc.ToString("X4", CultureInfo.InvariantCulture);
    }
}