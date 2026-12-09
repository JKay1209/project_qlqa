using System.Buffers;

namespace Client.Services
{
    internal class ImageService : ApiService
    {
        private const int BufferSize = 16 * 1024;          // kích thước 1 khối
        private const long MaxImageBytes = 5 * 1024 * 1024; // chặn ảnh quá lớn (5 MB)

        // Tải ảnh theo từng khối. progress báo phần trăm 0..100 (null nếu server không gửi Content-Length).
        public async Task<byte[]> DownloadMenuImageAsync(
            int menuItemId, IProgress<int>? progress = null, CancellationToken ct = default)
        {
            using var response = await OpenStreamAsync($"api/menu/{menuItemId}/image", ct);

            long? total = response.Content.Headers.ContentLength;
            if (total > MaxImageBytes)
                throw new InvalidDataException("Ảnh quá lớn.");

            await using var stream = await response.Content.ReadAsStreamAsync(ct);

            byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);   // tái sử dụng buffer, ít áp lực GC
            try
            {
                using var ms = new MemoryStream(total is > 0 ? (int)total.Value : 0);
                long received = 0;
                int lastPercent = -1;

                int n;
                while ((n = await stream.ReadAsync(buffer.AsMemory(0, BufferSize), ct)) > 0)
                {
                    received += n;
                    if (received > MaxImageBytes)
                        throw new InvalidDataException("Ảnh quá lớn.");

                    ms.Write(buffer, 0, n);

                    if (progress is not null && total is > 0)
                    {
                        int percent = (int)(received * 100 / total.Value);
                        if (percent != lastPercent) { lastPercent = percent; progress.Report(percent); }
                    }
                }

                if (total is > 0 && received != total)
                    throw new IOException("Ảnh tải về không đầy đủ.");

                return ms.ToArray();
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }
    }
}