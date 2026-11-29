using System.ComponentModel.DataAnnotations;

namespace Shop.Api.DTOs.Inventory;

public sealed record UpdateInventoryRequest([Range(0, int.MaxValue)] int Quantity);
