namespace Server.Config.Options;

// Ánh xạ mục "VietQr" trong appsettings.json: tài khoản ngân hàng nhận tiền của quán.
public class VietQROptions
{
    public const string SectionName = "VietQr";

    public string BankBin { get; set; } = "";        // mã BIN ngân hàng (6 số),
    public string AccountNo { get; set; } = "";      // số tài khoản nhận tiền
    public string AccountName { get; set; } = "";    // tên chủ tài khoản (chỉ để hiển thị)

    public bool IsConfigured => !string.IsNullOrWhiteSpace(BankBin) && !string.IsNullOrWhiteSpace(AccountNo);
}