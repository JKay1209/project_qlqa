using Client.Helpers;
using Client.Network.Http;
using Client.Network.Socket;
using Client.Network.Sockets;
using Client.Security;
using Client.Services;
using Shared.Constants;
using Shared.DTOs.Inventory;
using Shared.Enums;
using System.Globalization;
using System.Net;

namespace Client.LayoutLogics.Inventory;

// ===================== Model hiển thị (Layout chỉ bind, không tính toán) =====================
// Tên thuộc tính khớp DataPropertyName của cột trong InventoryForm.Designer.cs
internal sealed record IngredientRow(
    int Id, string Name, string Unit, string Quantity, string Min, string Supplier, string Status,
    bool IsLow, decimal MinValue, int? SupplierId);
internal sealed record SupplierRow(int Id, string Name, string Phone, string Address);
internal sealed record MovementRow(
    string Time, string Type, string Ingredient, string Quantity, string Cost,
    string Supplier, string Staff, string Note);

// Lựa chọn trong ComboBox (Id = 0: không chọn)
internal sealed record Option(int Id, string Text) { public override string ToString() => Text; }
internal sealed record TypeOption(InventoryMovementType Value, string Text) { public override string ToString() => Text; }

// Dữ liệu thuần cho biểu đồ: Helper quyết định cách vẽ
internal enum InventoryLevel { Low, Warning, Ok }
internal sealed record InventoryChartData(string Title, string[] Labels, double[] Percents, InventoryLevel[] Levels);

internal sealed record InventoryScreenData(
    string Summary,
    List<IngredientRow> Ingredients,
    List<SupplierRow> Suppliers,
    List<MovementRow> Movements,
    List<Option> IngredientOptions,
    List<Option> SupplierOptions,
    InventoryChartData Chart);

// Logic màn hình kho: Layout chỉ gọi hàm và hiển thị, không try/catch.
// Event Alerted được gọi từ luồng nền -> UI phải dùng Control.BeginInvoke.
internal sealed class InventoryLogic : IDisposable
{
    private const int MovementDays = 30;
    private const int ChartTop = 15;           // biểu đồ chỉ hiện 15 nguyên liệu thiếu nhất
    private const double MaxPercent = 300;     // thanh dài nhất = 300% mức tối thiểu
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    private readonly InventoryService _service = new();
    private RealtimeConnection? _rt;

    // Server báo nguyên liệu vừa xuống mức tối thiểu.
    public event Action<InventoryAlertEvent>? Alerted;

    // Khớp [Authorize] của InventoryController (Server vẫn kiểm tra lại)
    public static bool CanView(UserRole role) => role is UserRole.Admin or UserRole.Manager or UserRole.Kitchen;
    public static bool CanManage => SessionManager.Role is UserRole.Admin or UserRole.Manager;

    // Bếp chỉ được xuất kho
    public static IReadOnlyList<TypeOption> MoveTypes => CanManage
        ? [new(InventoryMovementType.Import, "Nhập kho"), new(InventoryMovementType.Export, "Xuất kho")]
        : [new(InventoryMovementType.Export, "Xuất kho")];

    // ===================== Vòng đời =====================
    public void Start()
    {
        if (_rt is not null) return;
        _rt = SocketManager.Realtime;
        _rt.InventoryAlert += OnAlert;
    }

    public void Dispose()
    {
        if (_rt is null) return;
        _rt.InventoryAlert -= OnAlert;
        _rt = null;
    }

    private void OnAlert(InventoryAlertEvent e) => Alerted?.Invoke(e);

    public static string AlertText(InventoryAlertEvent e)
        => $"CẢNH BÁO: {e.Name} sắp hết, còn {Qty(e.Quantity)} {e.Unit} (tối thiểu {Qty(e.MinQuantity)}).";

    // ===================== Tải toàn bộ dữ liệu màn hình =====================
    // Gọi 3 API song song, gộp thành 1 kết quả để Layout chỉ cần 1 lần gọi.
    public async Task<(bool Ok, InventoryScreenData? Data, string? Error)> LoadAsync(CancellationToken ct = default)
    {
        var ingT = RunAsync(() => _service.GetIngredientsAsync(ct));
        var supT = RunAsync(() => _service.GetSuppliersAsync(ct));
        var movT = RunAsync(() => _service.GetMovementsAsync(null, MovementDays, ct));
        await Task.WhenAll(ingT, supT, movT);

        if (!ingT.Result.Ok) return (false, null, ingT.Result.Error);
        if (!supT.Result.Ok) return (false, null, supT.Result.Error);
        if (!movT.Result.Ok) return (false, null, movT.Result.Error);

        return (true, ToScreenData(ingT.Result.Data!, supT.Result.Data!, movT.Result.Data!), null);
    }

    // ===================== Ghi (kiểm tra sớm, Server kiểm tra lại) =====================
    public Task<(bool Ok, string? Error)> MoveAsync(
        int ingredientId, InventoryMovementType type, decimal quantity, decimal? unitCost,
        int? supplierId, string? note, CancellationToken ct = default)
    {
        if (ingredientId <= 0) return Fail("Hãy chọn nguyên liệu.");
        if (quantity <= 0 || quantity > InventoryLimits.MaxQuantity) return Fail("Số lượng không hợp lệ.");
        if (note?.Length > InventoryLimits.MaxNoteLength) return Fail("Ghi chú quá dài.");
        if (type == InventoryMovementType.Import && !CanManage) return Fail("Bạn không có quyền nhập kho.");

        string? cleanNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        return WriteAsync(() => _service.MoveAsync(
            new InventoryMoveRequest(ingredientId, type, quantity, unitCost, supplierId, cleanNote), ct));
    }

    public Task<(bool Ok, string? Error)> SaveIngredientAsync(
        int id, string name, string unit, decimal minQuantity, int? supplierId, CancellationToken ct = default)
    {
        if (ValidateText(name, "Tên nguyên liệu", InventoryLimits.MaxNameLength) is { } e1) return Fail(e1);
        if (ValidateText(unit, "Đơn vị", InventoryLimits.MaxUnitLength) is { } e2) return Fail(e2);
        if (minQuantity < 0 || minQuantity > InventoryLimits.MaxQuantity) return Fail("Mức tối thiểu không hợp lệ.");

        var request = new SaveIngredientRequest(id, name.Trim(), unit.Trim(), minQuantity, supplierId);
        return WriteAsync(() => id == 0
            ? _service.CreateIngredientAsync(request, ct)
            : _service.UpdateIngredientAsync(request, ct));
    }

    public Task<(bool Ok, string? Error)> DeleteIngredientAsync(int id, CancellationToken ct = default)
        => WriteAsync(() => _service.DeleteIngredientAsync(id, ct));

    public Task<(bool Ok, string? Error)> SaveSupplierAsync(
        int id, string name, string? phone, string? address, CancellationToken ct = default)
    {
        if (ValidateText(name, "Tên nhà cung cấp", InventoryLimits.MaxNameLength) is { } e) return Fail(e);
        if (phone?.Length > InventoryLimits.MaxPhoneLength) return Fail("Số điện thoại quá dài.");
        if (address?.Length > InventoryLimits.MaxAddressLength) return Fail("Địa chỉ quá dài.");

        var request = new SaveSupplierRequest(id, name.Trim(), phone?.Trim(), address?.Trim());
        return WriteAsync(() => id == 0
            ? _service.CreateSupplierAsync(request, ct)
            : _service.UpdateSupplierAsync(request, ct));
    }

    // ===================== Đổi DTO -> dữ liệu hiển thị =====================
    private static InventoryScreenData ToScreenData(
        List<IngredientDto> ingredients, List<SupplierDto> suppliers, List<InventoryMovementDto> movements)
    {
        int low = ingredients.Count(i => i.IsLow);
        int warn = ingredients.Count(i => i.IsWarning);
        string summary =
            $"Nguyên liệu: {ingredients.Count}   |   Cần nhập: {low}   |   " +
            $"Sắp hết: {warn}   |   Đủ: {ingredients.Count - low - warn}";

        var ingRows = ingredients.Select(i => new IngredientRow(
            i.Id, i.Name, i.Unit, Qty(i.Quantity), Qty(i.MinQuantity), i.SupplierName ?? "",
            StatusText(i), i.IsLow, i.MinQuantity, i.SupplierId)).ToList();

        var supRows = suppliers.Select(s => new SupplierRow(s.Id, s.Name, s.Phone ?? "", s.Address ?? "")).ToList();

        var movRows = movements.Select(m => new MovementRow(
            m.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
            m.Type == InventoryMovementType.Import ? "Nhập" : "Xuất",
            m.IngredientName, $"{Qty(m.Quantity)} {m.Unit}",
            m.UnitCost is { } c ? MoneyFormat.Vnd(c) : "",
            m.SupplierName ?? "", m.StaffName, m.Note ?? "")).ToList();

        var ingOptions = ingredients.Select(i => new Option(i.Id, $"{i.Name} ({i.Unit})")).ToList();
        var supOptions = new List<Option> { new(0, "(Không chọn)") };
        supOptions.AddRange(suppliers.Select(s => new Option(s.Id, s.Name)));

        return new InventoryScreenData(summary, ingRows, supRows, movRows, ingOptions, supOptions, BuildChart(ingredients));
    }

    // Biểu đồ: tồn / mức tối thiểu (%). Đổi về % nên kg, lít, quả so sánh được với nhau.
    private static InventoryChartData BuildChart(List<IngredientDto> list)
    {
        var top = list.OrderBy(Percent).ThenBy(i => i.Name).Take(ChartTop).ToList();
        return new InventoryChartData(
            "Tồn kho / mức tối thiểu (%)  -  đỏ: cần nhập, vàng: sắp hết, xanh: đủ",
            top.Select(i => $"{i.Name} ({Qty(i.Quantity)}/{Qty(i.MinQuantity)} {i.Unit})").ToArray(),
            top.Select(Percent).ToArray(),
            top.Select(i => i.IsLow ? InventoryLevel.Low : i.IsWarning ? InventoryLevel.Warning : InventoryLevel.Ok).ToArray());
    }

    private static double Percent(IngredientDto i)
        => i.MinQuantity <= 0 ? MaxPercent : Math.Min(MaxPercent, (double)(i.Quantity / i.MinQuantity * 100m));

    private static string StatusText(IngredientDto i)
        => i.Quantity <= 0 ? "Hết hàng" : i.IsLow ? "Cần nhập" : i.IsWarning ? "Sắp hết" : "Đủ";

    private static string Qty(decimal q) => q.ToString("#,0.###", Vi);

    private static string? ValidateText(string? text, string what, int max)
    {
        string t = text?.Trim() ?? "";
        return t.Length is 0 || t.Length > max ? $"{what} phải từ 1 đến {max} ký tự." : null;
    }

    private static Task<(bool Ok, string? Error)> Fail(string error)
        => Task.FromResult<(bool, string?)>((false, error));

    // ===================== Xử lý lỗi chung =====================
    private static async Task<(bool Ok, string? Error)> WriteAsync(Func<Task> action)
    {
        var r = await RunAsync(async () => { await action(); return true; });
        return (r.Ok, r.Error);
    }

    private static async Task<(bool Ok, T? Data, string? Error)> RunAsync<T>(Func<Task<T>> action)
    {
        try { return (true, await action(), null); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        { return (false, default, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        { return (false, default, "Bạn không có quyền thực hiện thao tác kho này."); }
        catch (ApiException ex) { return (false, default, ex.Message); }
        catch (ApiTimeoutException) { return (false, default, "Hết thời gian chờ server."); }
        catch (ApiConnectionException) { return (false, default, "Không kết nối được tới server. Server đã bật chưa?"); }
        catch (OperationCanceledException) { return (false, default, "Đã hủy."); }
    }
}