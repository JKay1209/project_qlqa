namespace Server.Security;

// Task 26: khóa tạm khi đăng nhập sai nhiều lần.
// Đếm theo (IP, tên đăng nhập) để kẻ lạ không khóa hộ tài khoản người khác từ máy khác.
// Singleton, thread-safe (nhiều request HTTP chạy cùng lúc). Dữ liệu nằm trong RAM.
public sealed class LoginThrottle
{
    private const int MaxFailures = 5;                              // sai quá số này thì khóa
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);   // khoảng thời gian đếm
    private static readonly TimeSpan LockFor = TimeSpan.FromMinutes(5);    // thời gian khóa
    private const int PruneThreshold = 10_000;                      // quá nhiều mục thì dọn bớt

    private sealed class Entry
    {
        public int Failures;
        public DateTime FirstFailure;
        public DateTime? LockedUntil;
    }

    private readonly object _lock = new();
    private readonly Dictionary<string, Entry> _entries = new();

    public static string Key(string? ip, string username)
        => $"{ip}|{username.Trim().ToLowerInvariant()}";

    // true = đang bị khóa; remaining là thời gian còn lại
    public bool IsLocked(string key, out TimeSpan remaining)
    {
        remaining = TimeSpan.Zero;
        lock (_lock)
        {
            if (!_entries.TryGetValue(key, out var e) || e.LockedUntil is not { } until)
                return false;

            if (until <= DateTime.UtcNow)
            {
                _entries.Remove(key);   // hết hạn khóa -> làm lại từ đầu
                return false;
            }

            remaining = until - DateTime.UtcNow;
            return true;
        }
    }

    public void RecordFailure(string key)
    {
        lock (_lock)
        {
            var now = DateTime.UtcNow;
            if (_entries.Count > PruneThreshold) Prune(now);

            if (!_entries.TryGetValue(key, out var e) || now - e.FirstFailure > Window)
                _entries[key] = e = new Entry { FirstFailure = now };

            e.Failures++;
            if (e.Failures >= MaxFailures)
                e.LockedUntil = now + LockFor;
        }
    }

    public void RecordSuccess(string key)
    {
        lock (_lock) _entries.Remove(key);
    }

    // Xóa các mục đã hết hạn để kẻ dò hàng loạt tên giả không làm đầy RAM
    private void Prune(DateTime now)
    {
        var expired = _entries
            .Where(kv => kv.Value.LockedUntil is { } u ? u <= now : now - kv.Value.FirstFailure > Window)
            .Select(kv => kv.Key)
            .ToList();
        foreach (var k in expired) _entries.Remove(k);
    }
}