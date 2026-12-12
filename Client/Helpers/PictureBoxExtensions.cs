using System.Runtime.CompilerServices;

namespace Client.Helpers;

internal static class PictureBoxExtensions
{
    private static readonly ConditionalWeakTable<PictureBox, CancellationTokenSource> _running = new();

    // Gọi: _ = pic.LoadMenuImageAsync(item.Id, placeholder, progressBar);
    public static async Task LoadMenuImageAsync(
        this PictureBox pic, int menuItemId, Image? placeholder = null, ProgressBar? bar = null)
    {
        // Control bị dùng lại (cuộn danh sách): hủy lượt tải cũ để ảnh cũ không đè ảnh mới
        if (_running.TryGetValue(pic, out var prev)) { prev.Cancel(); _running.Remove(pic); }
        var cts = new CancellationTokenSource();
        _running.Add(pic, cts);

        pic.SizeMode = PictureBoxSizeMode.Zoom;
        pic.Image = placeholder;
        if (bar is not null) { bar.Value = 0; bar.Visible = true; }

        // Progress<T> tạo trên luồng UI nên callback tự marshal về luồng UI
        var progress = new Progress<int>(p => { if (bar is { IsDisposed: false }) bar.Value = p; });

        try
        {
            Bitmap? img = await MenuImageCache.GetAsync(menuItemId, progress, cts.Token);
            if (!cts.IsCancellationRequested && !pic.IsDisposed && img is not null)
                pic.Image = img;   // chạy trên luồng UI sau await
        }
        catch (OperationCanceledException) { }
        catch (Exception) { /* mất mạng / timeout: giữ placeholder */ }
        finally
        {
            if (bar is { IsDisposed: false }) bar.Visible = false;
        }
    }
}