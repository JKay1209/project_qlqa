using Shared.Enums;

namespace Shared.DTOs.Payment;

public sealed record PaymentRequest(int OrderId, PaymentMethod Method, decimal AmountPaid,
    decimal? ExpectedTotal = null, string? CustomerPhone = null);

public sealed record RewardRequest(string Phone, int RewardId, Guid RequestId);
public sealed record LoyaltyBalance(long Points);

public static class Rewards
{
    public static readonly (string Name, int Cost, string Image)[] Catalog =
    [
        ("Nước suối", 10, "nuoc_suoi.png"),
        ("Coca-Cola", 15, "cocacola.png"),
        ("Bia Tiger Bạc", 20, "bia_tiger_bac.png"),
        ("Bia Heineken Silver", 22, "bia_heineken_silver.png"),
        ("Strongbow", 25, "strongbow.png"),
        ("Đậu hũ chiên giòn mắm hành", 35, "dau_hu_mam_hanh.jpg"),
        ("Khoai tây chiên bơ tỏi", 35, "khoai_tay_bo_toi.jpg"),
        ("Chân gà sả tắc", 50, "chan_ga_sa_tac.jpg"),
        ("Nghêu hấp sả ớt", 50, "ngheu_hap_sa.jpg"),
        ("Cơm chiên hải sản", 60, "com_chien_hai_san.jpg"),
        ("Gỏi xoài khô cá sặc", 60, "goi_xoai_ca_sac.jpg"),
        ("Lẩu gà lá é", 160, "lau_ga_la_e.jpg")
    ];

    public static bool ValidPhone(string? phone) =>
        phone is { Length: >= 9 and <= 12 } && phone.All(char.IsAsciiDigit);
}
