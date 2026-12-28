using Client.Network.Socket;
using Client.Network.Sockets;
using Client.Security;
using Shared.Constants;
using Shared.DTOs.Menu;
using Shared.Enums;

namespace Client.LayoutLogics.Menu;

// Logic màn hình quản lý thực đơn / danh mục / khuyến mãi. Mọi thao tác đi qua Socket Protocol.
// Layout chỉ gọi hàm và hiển thị kết quả. Event Changed được gọi từ luồng nền -> UI phải dùng Control.BeginInvoke.
internal sealed class MenuLogic : IDisposable
{
    private RealtimeConnection? _rt;

    // Server báo thực đơn/khuyến mãi vừa đổi (do máy khác hoặc chính mình) -> UI gọi LoadAsync lại.
    public event Action? Changed;

    // Khớp RoutingRules.CanManageMenu phía Server (Server vẫn kiểm tra lại).
    public static bool CanManage => SessionManager.Role is UserRole.Admin or UserRole.Manager;

    public void Start(bool refreshOnConnect = false)
    {
        if (_rt is not null) return;
        _rt = SocketManager.Realtime;
        _rt.MenuChanged += OnChanged;
        if (refreshOnConnect) _rt.Authenticated += OnAuthenticated;
    }

    public void Dispose()
    {
        if (_rt is null) return;
        _rt.MenuChanged -= OnChanged;
        _rt.Authenticated -= OnAuthenticated;
        _rt = null;
    }

    private void OnChanged() => Changed?.Invoke();
    private void OnAuthenticated(UserRole role) => OnChanged();

    // ===================== Đọc / tìm kiếm =====================
    public Task<(bool Ok, MenuDto? Data, string? Error)> LoadAsync(
        int? categoryId = null, string? search = null, bool onlyAvailable = false, CancellationToken ct = default)
    {
        if (_rt is null) return Task.FromResult<(bool, MenuDto?, string?)>((false, null, "Màn hình chưa khởi động."));
        if (search is { Length: > MenuLimits.MaxSearchLength })
            return Task.FromResult<(bool, MenuDto?, string?)>((false, null, $"Từ khóa tối đa {MenuLimits.MaxSearchLength} ký tự."));

        return Guard(() => _rt.GetMenuAsync(new MenuQueryRequest(categoryId, search?.Trim(), onlyAvailable), ct));
    }

    public Task<(bool Ok, List<PromotionDto>? Data, string? Error)> LoadPromotionsAsync(CancellationToken ct = default)
        => _rt is null
            ? Task.FromResult<(bool, List<PromotionDto>?, string?)>((false, null, "Màn hình chưa khởi động."))
            : Guard(() => _rt.GetPromotionsAsync(ct));

    // ===================== Món =====================
    public Task<(bool Ok, string? Error)> AddItemAsync(SaveMenuItemRequest r, CancellationToken ct = default)
        => Write(ValidateItem(r), rt => rt.AddMenuItemAsync(r with { Id = 0 }, ct));

    public Task<(bool Ok, string? Error)> UpdateItemAsync(SaveMenuItemRequest r, CancellationToken ct = default)
        => Write(ValidateItem(r), rt => rt.UpdateMenuItemAsync(r, ct));

    public Task<(bool Ok, string? Error)> DeleteItemAsync(int id, CancellationToken ct = default)
        => Write(null, rt => rt.DeleteMenuItemAsync(id, ct));

    // ===================== Danh mục =====================
    public Task<(bool Ok, string? Error)> AddCategoryAsync(string name, CancellationToken ct = default)
        => Write(ValidateName(name, "Tên danh mục"), rt => rt.AddCategoryAsync(name.Trim(), ct));

    public Task<(bool Ok, string? Error)> UpdateCategoryAsync(int id, string name, CancellationToken ct = default)
        => Write(ValidateName(name, "Tên danh mục"), rt => rt.UpdateCategoryAsync(id, name.Trim(), ct));

    public Task<(bool Ok, string? Error)> DeleteCategoryAsync(int id, CancellationToken ct = default)
        => Write(null, rt => rt.DeleteCategoryAsync(id, ct));

    // ===================== Khuyến mãi =====================
    // Thời gian truyền vào là giờ máy (Local) hoặc UTC đều được, Server đổi về UTC.
    public Task<(bool Ok, string? Error)> AddPromotionAsync(PromotionDto p, CancellationToken ct = default)
        => Write(ValidatePromotion(p), rt => rt.AddPromotionAsync(p with { Id = 0 }, ct));

    public Task<(bool Ok, string? Error)> UpdatePromotionAsync(PromotionDto p, CancellationToken ct = default)
        => Write(ValidatePromotion(p), rt => rt.UpdatePromotionAsync(p, ct));

    public Task<(bool Ok, string? Error)> DeletePromotionAsync(int id, CancellationToken ct = default)
        => Write(null, rt => rt.DeletePromotionAsync(id, ct));

    // ===================== Kiểm tra sớm (Server kiểm tra lại) =====================
    private static string? ValidateName(string? name, string what)
    {
        string n = name?.Trim() ?? "";
        return n.Length is 0 or > MenuLimits.MaxNameLength
            ? $"{what} phải từ 1 đến {MenuLimits.MaxNameLength} ký tự."
            : null;
    }

    private static string? ValidateItem(SaveMenuItemRequest r)
    {
        if (ValidateName(r.Name, "Tên món") is { } e) return e;
        if (r.Price <= 0 || r.Price > MenuLimits.MaxPrice) return "Giá không hợp lệ.";
        if (r.Description?.Length > MenuLimits.MaxDescriptionLength) return "Mô tả quá dài.";
        if (r.ImageUrl?.Length > MenuLimits.MaxImageUrlLength) return "Đường dẫn ảnh quá dài.";
        return null;
    }

    private static string? ValidatePromotion(PromotionDto p)
    {
        if (ValidateName(p.Name, "Tên khuyến mãi") is { } e) return e;
        if (p.DiscountPercent is < MenuLimits.MinDiscountPercent or > MenuLimits.MaxDiscountPercent)
            return $"Mức giảm phải từ {MenuLimits.MinDiscountPercent}% đến {MenuLimits.MaxDiscountPercent}%.";
        if (p.EndDate < p.StartDate) return "Ngày kết thúc phải sau ngày bắt đầu.";
        if (p.CategoryId is not null && p.MenuItemId is not null) return "Chỉ chọn một món hoặc một danh mục.";
        return null;
    }

    // ===================== Gửi lệnh =====================
    private async Task<(bool Ok, string? Error)> Write(string? validationError, Func<RealtimeConnection, Task<(bool Ok, string? Error)>> send)
    {
        if (validationError is not null) return (false, validationError);
        if (_rt is null) return (false, "Màn hình chưa khởi động.");
        if (!CanManage) return (false, "Bạn không có quyền sửa thực đơn.");

        // Không sửa dữ liệu cục bộ: Server broadcast MENU_CHANGED cho cả người gửi -> Changed -> tải lại
        try { return await send(_rt); }
        catch (OperationCanceledException) { return (false, "Đã hủy."); }
    }

    private static async Task<(bool Ok, T? Data, string? Error)> Guard<T>(Func<Task<(bool Ok, T? Data, string? Error)>> call)
    {
        try { return await call(); }
        catch (OperationCanceledException) { return (false, default, "Đã hủy."); }
    }
}
