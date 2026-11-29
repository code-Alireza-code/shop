namespace Shop.Api.DTOs.Categories;

public sealed record CategoryResponse(int Id, string Name, string? Description, DateTime CreatedAt);
