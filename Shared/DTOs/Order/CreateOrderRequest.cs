namespace Shared.DTOs.Order;

public sealed record CreateOrderRequest(int TableId, List<OrderRequest> Items, int? ExpectedOrderId = null);
