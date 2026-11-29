using System.ComponentModel.DataAnnotations;

namespace Shop.Api.DTOs.Categories;

public sealed record CreateCategoryRequest(
  [Required]
  [StringLength(100, MinimumLength = 2)]
  string Name,
      [StringLength(500)] string? Description
);
