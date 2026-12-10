using System.Collections.Concurrent;
using System.Text.Json;
using Shared.DTOs.Common;
using Shared.DTOs.Menu;
using Shared.Protocol;
using Shared.Serialization;

namespace Client.Network.Sockets;

// Phần thực đơn / khuyến mãi của RealtimeConnection (cần thêm từ khóa `partial` ở file gốc, xem EDITS.md).
internal sealed partial class RealtimeConnection
{
    // Yêu cầu có dữ liệu trả về (DATA), tách riêng với _pending (chỉ ACK/NAK)
    private readonly ConcurrentDictionary<Guid, TaskCompletionSource<(bool Ok, string? Json, string? Error)>> _pendingData = new();

    // Server báo thực đơn/khuyến mãi vừa đổi -> màn hình nên tải lại. Gọi từ luồng nền: dùng BeginInvoke.
    public event Action? MenuChanged;

    // ===================== Đọc =====================
    public Task<(bool Ok, MenuDto? Data, string? Error)> GetMenuAsync(MenuQueryRequest query, CancellationToken ct = default)
        => RequestDataAsync<MenuQueryRequest, MenuDto>(Protocol.MenuGet, query, ct);

    public Task<(bool Ok, List<PromotionDto>? Data, string? Error)> GetPromotionsAsync(CancellationToken ct = default)
        => RequestDataAsync<object, List<PromotionDto>>(Protocol.PromoGet, new object(), ct);

    // ===================== Ghi (ACK / NAK) =====================
    public Task<(bool Ok, string? Error)> AddMenuItemAsync(SaveMenuItemRequest r, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuItemAdd, r, ct);
    public Task<(bool Ok, string? Error)> UpdateMenuItemAsync(SaveMenuItemRequest r, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuItemUpdate, r, ct);
    public Task<(bool Ok, string? Error)> DeleteMenuItemAsync(int id, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuItemDelete, new EntityIdRequest(id), ct);

    public Task<(bool Ok, string? Error)> AddCategoryAsync(string name, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuCatAdd, new SaveCategoryRequest(0, name), ct);
    public Task<(bool Ok, string? Error)> UpdateCategoryAsync(int id, string name, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuCatUpdate, new SaveCategoryRequest(id, name), ct);
    public Task<(bool Ok, string? Error)> DeleteCategoryAsync(int id, CancellationToken ct = default)
        => RequestAsync(Protocol.MenuCatDelete, new EntityIdRequest(id), ct);

    public Task<(bool Ok, string? Error)> AddPromotionAsync(PromotionDto p, CancellationToken ct = default)
        => RequestAsync(Protocol.PromoAdd, p, ct);
    public Task<(bool Ok, string? Error)> UpdatePromotionAsync(PromotionDto p, CancellationToken ct = default)
        => RequestAsync(Protocol.PromoUpdate, p, ct);
    public Task<(bool Ok, string? Error)> DeletePromotionAsync(int id, CancellationToken ct = default)
        => RequestAsync(Protocol.PromoDelete, new EntityIdRequest(id), ct);

    // ===================== Nội bộ =====================
    private async Task<(bool Ok, TResp? Data, string? Error)> RequestDataAsync<TReq, TResp>(
        string command, TReq body, CancellationToken ct)
    {
        if (!_authenticated) return (false, default, "Chưa kết nối tới Server.");

        var id = Guid.NewGuid();
        var reply = new TaskCompletionSource<(bool Ok, string? Json, string? Error)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingData[id] = reply;
        try
        {
            string json = JsonSerializer.Serialize(body, JsonDefaults.Options);
            if (!await _socket.SendLineAsync($"{command}|{id:N}|{json}", ct))
                return (false, default, "Mất kết nối tới Server.");

            var r = await reply.Task.WaitAsync(ReplyTimeout, ct);
            if (!r.Ok) return (false, default, r.Error);

            return (true, JsonSerializer.Deserialize<TResp>(r.Json!, JsonDefaults.Options), null);
        }
        catch (TimeoutException)
        {
            return (false, default, "Server không phản hồi.");
        }
        catch (JsonException)
        {
            return (false, default, "Dữ liệu Server trả về không hợp lệ.");
        }
        finally
        {
            _pendingData.TryRemove(id, out _);
        }
    }

    // Gọi ở đầu OnMessageReceived. Trả true nếu dòng này đã được xử lý ở đây.
    private bool TryHandleMenuMessage(string command, string body)
    {
        switch (command)
        {
            case Protocol.MenuChanged:
                MenuChanged?.Invoke();
                return true;

            case Protocol.Data:
                {
                    string[] p = body.Split(Protocol.Separator, 2);
                    if (p.Length == 2 && TryTakeData(p[0], out var reply))
                    {
                        reply.TrySetResult((true, p[1], null));
                        return true;
                    }
                    return false;
                }

            case Protocol.Nak:
                {
                    string[] p = body.Split(Protocol.Separator, 2);
                    if (!TryTakeData(p[0], out var reply)) return false;   // NAK của yêu cầu ACK thường: để code gốc xử lý
                    reply.TrySetResult((false, null, p.Length == 2 ? Read<ErrorResponse>(p[1]).Message : "Server từ chối."));
                    return true;
                }

            case Protocol.Retry:
                {
                    if (!TryTakeData(body, out var reply)) return false;
                    reply.TrySetResult((false, null, "Server đang lỗi, hãy thử lại."));
                    return true;
                }
        }
        return false;
    }

    private bool TryTakeData(string idText, out TaskCompletionSource<(bool Ok, string? Json, string? Error)> reply)
    {
        reply = null!;
        return Guid.TryParseExact(idText, "N", out var id) && _pendingData.TryGetValue(id, out reply!);
    }

    private void FailPendingData(string error)
    {
        foreach (var r in _pendingData.Values)
            r.TrySetResult((false, null, error));
    }
}