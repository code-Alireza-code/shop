using Shop.Api.DTOs.Products;

namespace Shop.Api.Services.Interfaces;

public interface IProductService
{
  Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken);

  Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

  Task<ServiceResult<ProductResponse>> CreateAsync(
    CreateProductRequest request,
    CancellationToken cancellationToken
  );

  Task<ServiceResult<ProductResponse>> UpdateAsync(
    int id,
    string name,
    string? description,
    decimal price,
    int categoryId,
    string sku,
    CancellationToken cancellationToken
  );

  Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken);
}
