using Client.Network.Http;
using Client.Services;
using System.Net;

namespace Client.Helpers;

// LRU cache ảnh món. Gộp các yêu cầu cùng một ảnh, giới hạn số lượt tải song song.
internal static class MenuImageCache
{
    private const int MaxCached = 200;
    private const int MaxSide = 256;          // thu nhỏ ảnh để đỡ tốn RAM

    private static readonly object _lock = new();
    private static readonly LinkedList<(int Id, Bitmap Img)> _lru = new();
    private static readonly Dictionary<int, LinkedListNode<(int Id, Bitmap Img)>> _map = new();
    private static readonly Dictionary<int, Task<Bitmap?>> _loading = new();
    private static readonly SemaphoreSlim _gate = new(4);   // tối đa 4 ảnh tải cùng lúc
    private static readonly ImageService _service = new();

    public static bool TryGet(int id, out Bitmap? image)
    {
        lock (_lock)
        {
            if (_map.TryGetValue(id, out var node))
            {
                _lru.Remove(node); _lru.AddFirst(node);   // dùng gần nhất lên đầu
                image = node.Value.Img;
                return true;
            }
        }
        image = null;
        return false;
    }

    // null = món không có ảnh / ảnh lỗi. Có thể ném ApiConnectionException/ApiTimeoutException khi mất mạng.
    public static async Task<Bitmap?> GetAsync(int id, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        if (TryGet(id, out var cached)) return cached;

        Task<Bitmap?> task;
        lock (_lock)
        {
            if (!_loading.TryGetValue(id, out task!))
                // Task.Run: đảm bảo LoadAsync không chạy đồng bộ trong lock
                _loading[id] = task = Task.Run(() => LoadAsync(id, progress));
        }

        // Một người hủy không làm hỏng lượt tải của người khác
        return await task.WaitAsync(ct);
    }

    private static async Task<Bitmap?> LoadAsync(int id, IProgress<int>? progress)
    {
        await _gate.WaitAsync();
        try
        {
            byte[] bytes = await _service.DownloadMenuImageAsync(id, progress);
            Bitmap bmp = Decode(bytes);   // đã ở luồng nền nhờ Task.Run phía trên
            Put(id, bmp);
            return bmp;
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return null; }
        catch (Exception ex) when (ex is InvalidDataException or IOException or ArgumentException or OutOfMemoryException)
        {
            return null;   // file hỏng / không phải ảnh
        }
        finally
        {
            _gate.Release();
            lock (_lock) _loading.Remove(id);
        }
    }

    // Giải mã + thu nhỏ. Copy ra Bitmap mới để không phụ thuộc MemoryStream.
    private static Bitmap Decode(byte[] bytes)
    {
        using var ms = new MemoryStream(bytes);
        using var src = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true);

        float scale = Math.Min(1f, (float)MaxSide / Math.Max(src.Width, src.Height));
        int w = Math.Max(1, (int)(src.Width * scale));
        int h = Math.Max(1, (int)(src.Height * scale));

        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.DrawImage(src, 0, 0, w, h);
        return bmp;
    }

    private static void Put(int id, Bitmap bmp)
    {
        lock (_lock)
        {
            if (_map.TryGetValue(id, out var old)) { _lru.Remove(old); _map.Remove(id); }

            _map[id] = _lru.AddFirst((id, bmp));

            while (_lru.Count > MaxCached)
            {
                var last = _lru.Last!;
                _map.Remove(last.Value.Id);
                _lru.RemoveLast();
                // KHÔNG Dispose: PictureBox có thể còn đang vẽ ảnh này
            }
        }
    }
}