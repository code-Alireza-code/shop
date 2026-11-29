using System.ComponentModel.DataAnnotations;

namespace Shop.Api.DTOs.Products;

public sealed record UpdateProductRequest(
  [Required][StringLength(200, MinimumLength = 2)] string Name,
  [StringLength(500)] string? Description,
  [Range(typeof(decimal), "0", "9999999999999999.99")] decimal Price,
  [Range(1, int.MaxValue)] int CategoryId,
  [Required][StringLength(50, MinimumLength = 3)] string SKU
);
