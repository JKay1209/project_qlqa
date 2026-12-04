using Shared.DTOs.Table;

namespace Server.Network;

// Khóa bàn kiểu "lease": có chủ sở hữu (session) và hạn dùng.
// Singleton, thread-safe. Mọi thao tác nằm trong MỘT mutex nên lấy nhiều bàn là
// all-or-nothing và không thể deadlock.
public sealed class TableLockManager
{
    public static readonly TimeSpan DefaultLease = TimeSpan.FromSeconds(60);

    private sealed record Lease(int SessionId, int UserId, DateTime ExpiresAtUtc);

    private readonly object _gate = new();
    private readonly Dictionary<int, Lease> _leases = new();

    // true = giữ được TẤT CẢ bàn. Chính chủ gọi lại thì được gia hạn.
    // false = có bàn đang do session khác giữ (busyTableId).
    public bool TryAcquire(IEnumerable<int> tableIds, int sessionId, int userId,
        out int busyTableId, TimeSpan? lease = null)
    {
        var ids = tableIds.Distinct().ToList();
        busyTableId = 0;

        lock (_gate)
        {
            var now = DateTime.UtcNow;
            PruneExpired(now);

            foreach (int id in ids)
            {
                if (_leases.TryGetValue(id, out var held) && held.SessionId != sessionId)
                {
                    busyTableId = id;
                    return false;
                }
            }

            var until = now + (lease ?? DefaultLease);
            foreach (int id in ids)
                _leases[id] = new Lease(sessionId, userId, until);
            return true;
        }
    }

    public bool HoldsAll(IEnumerable<int> tableIds, int sessionId)
    {
        lock (_gate)
        {
            var now = DateTime.UtcNow;
            return tableIds.All(id => _leases.TryGetValue(id, out var l)
                                      && l.SessionId == sessionId && l.ExpiresAtUtc > now);
        }
    }

    // Chỉ nhả khóa của chính session này. Trả true nếu có gì thay đổi.
    public bool Release(IEnumerable<int> tableIds, int sessionId)
    {
        lock (_gate)
        {
            bool changed = false;
            foreach (int id in tableIds)
            {
                if (_leases.TryGetValue(id, out var l) && l.SessionId == sessionId)
                {
                    _leases.Remove(id);
                    changed = true;
                }
            }
            return changed;
        }
    }

    // Client ngắt kết nối: nhả mọi khóa của nó.
    public bool ReleaseAll(int sessionId)
    {
        lock (_gate)
        {
            var mine = _leases.Where(kv => kv.Value.SessionId == sessionId)
                              .Select(kv => kv.Key).ToList();
            foreach (int id in mine) _leases.Remove(id);
            return mine.Count > 0;
        }
    }

    public List<TableLockDto> Snapshot()
    {
        lock (_gate)
        {
            PruneExpired(DateTime.UtcNow);
            return _leases.OrderBy(kv => kv.Key)
                .Select(kv => new TableLockDto(kv.Key, kv.Value.UserId, kv.Value.ExpiresAtUtc))
                .ToList();
        }
    }

    private void PruneExpired(DateTime now)   // luôn gọi trong lock
    {
        foreach (int id in _leases.Where(kv => kv.Value.ExpiresAtUtc <= now)
                                  .Select(kv => kv.Key).ToList())
            _leases.Remove(id);
    }
}