using Shared.Constants;
using Shared.DTOs.Auth;
using Shared.DTOs.Inventory;

namespace Client.Services
{
    // Gọi API kho nguyên liệu (Task 32).
    internal class InventoryService : ApiService
    {
        private static string R(string route) => route.TrimStart('/');

        // ---- Nguyên liệu ----
        public Task<List<IngredientDto>> GetIngredientsAsync(CancellationToken ct = default)
            => GetAsync<List<IngredientDto>>(R(ApiRoutes.InventoryIngredients), ct);

        public Task<MessageResponse> CreateIngredientAsync(SaveIngredientRequest r, CancellationToken ct = default)
            => PostAsync<MessageResponse>(R(ApiRoutes.InventoryIngredients), r, ct);

        public Task<MessageResponse> UpdateIngredientAsync(SaveIngredientRequest r, CancellationToken ct = default)
            => PutAsync<MessageResponse>($"{R(ApiRoutes.InventoryIngredients)}/{r.Id}", r, ct);

        public Task<MessageResponse> DeleteIngredientAsync(int id, CancellationToken ct = default)
            => DeleteAsync($"{R(ApiRoutes.InventoryIngredients)}/{id}", ct);

        // ---- Nhà cung cấp ----
        public Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct = default)
            => GetAsync<List<SupplierDto>>(R(ApiRoutes.InventorySuppliers), ct);

        public Task<MessageResponse> CreateSupplierAsync(SaveSupplierRequest r, CancellationToken ct = default)
            => PostAsync<MessageResponse>(R(ApiRoutes.InventorySuppliers), r, ct);

        public Task<MessageResponse> UpdateSupplierAsync(SaveSupplierRequest r, CancellationToken ct = default)
            => PutAsync<MessageResponse>($"{R(ApiRoutes.InventorySuppliers)}/{r.Id}", r, ct);

        // ---- Nhập / xuất ----
        public Task<List<InventoryMovementDto>> GetMovementsAsync(int? ingredientId, int days, CancellationToken ct = default)
            => GetAsync<List<InventoryMovementDto>>(
                $"{R(ApiRoutes.InventoryMovements)}?days={days}" + (ingredientId is int id ? $"&ingredientId={id}" : ""), ct);

        public Task<InventoryMoveResult> MoveAsync(InventoryMoveRequest r, CancellationToken ct = default)
            => PostAsync<InventoryMoveResult>(R(ApiRoutes.InventoryMovements), r, ct);
    }
}