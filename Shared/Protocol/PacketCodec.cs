using System.Security.Cryptography;
using System.Text;

namespace Shared.Protocol;

// Bọc/mở 1 dòng giao thức: "QL1|base64(nonce + tag + ciphertext)" bằng AES-256-GCM.
// Mỗi lần gọi tạo AesGcm riêng nên dùng được từ nhiều luồng.
public sealed class PacketCodec
{
    public const string Magic = "QL1";
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private static readonly byte[] Aad = Encoding.ASCII.GetBytes(Magic);
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    private readonly byte[] _key;

    public PacketCodec(byte[] key)
    {
        if (key.Length != 32)
            throw new ArgumentException("Khóa AES phải đúng 32 byte (AES-256).", nameof(key));
        _key = key;
    }

    public static PacketCodec FromBase64(string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
            throw new InvalidOperationException(
                "Chưa cấu hình khóa AES (SocketServer:AesKey / biến môi trường QLQA_AES_KEY).");
        try
        {
            return new PacketCodec(Convert.FromBase64String(base64.Trim()));
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            throw new InvalidOperationException("Khóa AES phải là base64 của đúng 32 byte.", ex);
        }
    }

    public string Encode(string plain)
    {
        byte[] data = Encoding.UTF8.GetBytes(plain);
        byte[] buf = new byte[NonceSize + TagSize + data.Length];

        var nonce = buf.AsSpan(0, NonceSize);
        var tag = buf.AsSpan(NonceSize, TagSize);
        var cipher = buf.AsSpan(NonceSize + TagSize);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, data, cipher, tag, Aad);

        return $"{Magic}|{Convert.ToBase64String(buf)}";
    }

    // false = gói sai định dạng / sai khóa / bị sửa; error là lý do (để log).
    public bool TryDecode(string line, out string plain, out string? error)
    {
        plain = "";

        int sep = line.IndexOf(Protocol.Separator);
        if (sep < 0 || !line.AsSpan(0, sep).SequenceEqual(Magic))
        {
            error = "sai Magic/version";
            return false;
        }

        var b64 = line.AsSpan(sep + 1);
        byte[] buf = new byte[b64.Length * 3 / 4 + 3];
        if (!Convert.TryFromBase64Chars(b64, buf, out int len))
        {
            error = "base64 không hợp lệ";
            return false;
        }
        if (len < NonceSize + TagSize)
        {
            error = "gói quá ngắn";
            return false;
        }

        var nonce = buf.AsSpan(0, NonceSize);
        var tag = buf.AsSpan(NonceSize, TagSize);
        var cipher = buf.AsSpan(NonceSize + TagSize, len - NonceSize - TagSize);
        byte[] data = new byte[cipher.Length];

        try
        {
            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(nonce, cipher, tag, data, Aad);
            plain = StrictUtf8.GetString(data);
        }
        catch (Exception ex) when (ex is CryptographicException or ArgumentException)
        {
            error = "giải mã AES lỗi";
            return false;
        }

        error = null;
        return true;
    }
}