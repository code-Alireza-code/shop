namespace Shop.Api.DTOs.Inventory;

public sealed record InventoryResponse(int ProductId, int Quantity, DateTime UpdatedAt);
