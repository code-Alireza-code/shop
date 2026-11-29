using Shop.Api.Entities;

namespace Shop.Api.Repositories.Interfaces;

public interface IProductRepository
{
  Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);

  Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);

  Task<Product> CreateAsync(
    string name,
    string? description,
    decimal price,
    int categoryId,
    string sku,
    CancellationToken cancellationToken
  );

  Task<Product?> UpdateAsync(
    int id,
    string Name,
    string? Description,
    decimal Price,
    int CategoryId,
    string SKU,
    CancellationToken cancellationToken
  );

  Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

  Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken);

  Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken);

  Task<bool> ExistsBySkuAsync(
    string sku,
    int excludedProductId,
    CancellationToken cancellationToken
  );
}
