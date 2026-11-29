namespace Shop.Api.DTOs.Products;

public sealed record ProductResponse(
  int Id,
  string Name,
  string? Description,
  decimal Price,
  int CategoryId,
  string SKU,
  bool IsActive,
  DateTime CreatedAt,
  DateTime UpdatedAt
);
