using QRCoder;

namespace Client.Helpers;

// Vẽ chuỗi VietQR thành ảnh mã QR.
internal static class QRHelper
{
    public static Bitmap Create(string payload, int pixelsPerModule = 8)
    {
        using var generator = new QRCodeGenerator();
        using QRCodeData data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        using var png = new PngByteQRCode(data);
        byte[] bytes = png.GetGraphic(pixelsPerModule);

        using var ms = new MemoryStream(bytes);
        using var decoded = Image.FromStream(ms);
        return new Bitmap(decoded);  
    }
}
