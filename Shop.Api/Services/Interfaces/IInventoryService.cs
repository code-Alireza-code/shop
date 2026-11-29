using Shop.Api.DTOs.Inventory;

namespace Shop.Api.Services.Interfaces;

public interface IInventoryService
{
  Task<IReadOnlyList<InventoryResponse>> GetAllAsync(CancellationToken cancellationToken);

  Task<InventoryResponse?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);

  Task<ServiceResult<InventoryResponse>> CreateAsync(
    CreateInventoryRequest request,
    CancellationToken cancellationToken
  );

  Task<InventoryResponse?> UpdateAsync(
    int productId,
    UpdateInventoryRequest request,
    CancellationToken cancellationToken
  );
  Task<ServiceResult<bool>> DeleteAsync(int productId, CancellationToken cancellationToken);
}
