using System.ComponentModel.DataAnnotations;

namespace Shop.Api.DTOs.Inventory;

public sealed record CreateInventoryRequest(
  [Range(1, int.MaxValue)] int ProductId,
  [Range(0, int.MaxValue)] int Quantity
);
