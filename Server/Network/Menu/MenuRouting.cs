using System.Text.Json;
using Server.Network.Tcp;
using Shared.Constants;
using Shared.DTOs.Menu;
using Shared.Protocol;
using Shared.Serialization;
using Server.Network.Routing;

namespace Server.Network.Menu;

// Nghiệp vụ thực đơn cho Socket Server (tách interface để tầng mạng không phụ thuộc EF Core).
// Sai nghiệp vụ -> ném RouteRejectedException (Client nhận NAK).
public interface IMenuBackend
{
    Task<MenuDto> GetMenuAsync(MenuQueryRequest query, CancellationToken ct);
    Task SaveItemAsync(SaveMenuItemRequest request, bool create, CancellationToken ct);
    Task DeleteItemAsync(int id, CancellationToken ct);
    Task SaveCategoryAsync(SaveCategoryRequest request, bool create, CancellationToken ct);
    Task DeleteCategoryAsync(int id, CancellationToken ct);
    Task<List<PromotionDto>> GetPromotionsAsync(CancellationToken ct);
    Task SavePromotionAsync(PromotionDto request, bool create, CancellationToken ct);
    Task DeletePromotionAsync(int id, CancellationToken ct);
}

// Xử lý các lệnh MENU_* / PROMO_*: kiểm tra quyền -> gọi nghiệp vụ -> trả DATA hoặc ACK + broadcast MENU_CHANGED.
// Được MessageRouter gọi (trong try/catch của router: RouteRejectedException -> NAK, lỗi khác -> RETRY).
public sealed class MenuCommandHandler(IMenuBackend backend)
{
    public async Task HandleAsync(SessionUser user, string command, Guid id, string json,
        Action<Outbound> emit, Action<string> reply, CancellationToken ct)
    {
        bool isRead = command is Protocol.MenuGet or Protocol.PromoGet;
        if (isRead && !RoutingRules.IsStaff(user.Role))
            throw new RouteRejectedException("Bạn không có quyền xem thực đơn.");
        if (!isRead && !RoutingRules.CanManageMenu(user.Role))
            throw new RouteRejectedException("Chỉ Chủ quán/Quản lý được sửa thực đơn và khuyến mãi.");

        switch (command)
        {
            case Protocol.MenuGet:
                {
                    var query = Read<MenuQueryRequest>(json);
                    if (query.Search is { Length: > MenuLimits.MaxSearchLength })
                        throw new RouteRejectedException($"Từ khóa tối đa {MenuLimits.MaxSearchLength} ký tự.");
                    reply(Data(id, await backend.GetMenuAsync(query, ct)));
                    return;
                }
            case Protocol.PromoGet:
                reply(Data(id, await backend.GetPromotionsAsync(ct)));
                return;

            case Protocol.MenuItemAdd:
                await backend.SaveItemAsync(Read<SaveMenuItemRequest>(json), create: true, ct); break;
            case Protocol.MenuItemUpdate:
                await backend.SaveItemAsync(Read<SaveMenuItemRequest>(json), create: false, ct); break;
            case Protocol.MenuItemDelete:
                await backend.DeleteItemAsync(Read<EntityIdRequest>(json).Id, ct); break;

            case Protocol.MenuCatAdd:
                await backend.SaveCategoryAsync(Read<SaveCategoryRequest>(json), create: true, ct); break;
            case Protocol.MenuCatUpdate:
                await backend.SaveCategoryAsync(Read<SaveCategoryRequest>(json), create: false, ct); break;
            case Protocol.MenuCatDelete:
                await backend.DeleteCategoryAsync(Read<EntityIdRequest>(json).Id, ct); break;

            case Protocol.PromoAdd:
                await backend.SavePromotionAsync(Read<PromotionDto>(json), create: true, ct); break;
            case Protocol.PromoUpdate:
                await backend.SavePromotionAsync(Read<PromotionDto>(json), create: false, ct); break;
            case Protocol.PromoDelete:
                await backend.DeletePromotionAsync(Read<EntityIdRequest>(json).Id, ct); break;

            default:
                throw new RouteRejectedException("Lệnh không hợp lệ.");
        }

        reply($"{Protocol.Ack}|{id:N}");
        emit(new Outbound(Protocol.MenuChanged, Audience: RoutingRules.IsStaff));   // mọi máy tự tải lại
    }

    private static string Data<T>(Guid id, T body)
        => $"{Protocol.Data}|{id:N}|{JsonSerializer.Serialize(body, JsonDefaults.Options)}";

    private static T Read<T>(string json) where T : class
        => JsonSerializer.Deserialize<T>(json, JsonDefaults.Options)
           ?? throw new RouteRejectedException("Dữ liệu không hợp lệ.");
}