using Shop.Api.Entities;

namespace Shop.Api.Repositories.Interfaces;

public interface IInventoryRepository
{
  Task<IReadOnlyList<Inventory>> GetAllAsync(CancellationToken cancellationToken);
  Task<Inventory?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
  Task<Inventory> CreateAsync(int productId, int quantity, CancellationToken cancellationToken);
  Task<Inventory?> UpdateQuantityAsync(
    int productId,
    int quantity,
    CancellationToken cancellationToken
  );
  Task<bool> ExistsByProductIdAsync(int productId, CancellationToken cancellationToken);

  Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken);
}
