using System.Net;

namespace Server.Network.Tcp;

// Task 26: chặn tạm IP hay vi phạm (bị ngắt vì gửi sai / gửi quá nhanh nhiều lần).
// Chỉ luồng select dùng nên không cần khóa. IP loopback (127.0.0.1) không bao giờ bị chặn để dễ test.
public sealed class IpBanList
{
    private readonly Dictionary<IPAddress, (int Count, DateTime Last)> _strikes = new();
    private readonly Dictionary<IPAddress, DateTime> _bans = new();

    public bool IsBanned(IPAddress ip, out TimeSpan remaining)
    {
        remaining = TimeSpan.Zero;
        if (!_bans.TryGetValue(ip, out var until)) return false;

        if (until <= DateTime.UtcNow)
        {
            _bans.Remove(ip);
            return false;
        }

        remaining = until - DateTime.UtcNow;
        return true;
    }

    // Ghi 1 lần vi phạm. Trả true nếu lần này vừa kích hoạt ban.
    // Các lần vi phạm cách nhau quá banFor thì tính lại từ đầu.
    public bool AddStrike(IPAddress ip, int threshold, TimeSpan banFor)
    {
        if (IPAddress.IsLoopback(ip)) return false;

        var now = DateTime.UtcNow;
        _strikes.TryGetValue(ip, out var s);
        int count = now - s.Last > banFor ? 1 : s.Count + 1;

        if (count >= threshold)
        {
            _strikes.Remove(ip);
            _bans[ip] = now + banFor;
            return true;
        }

        _strikes[ip] = (count, now);
        return false;
    }
}