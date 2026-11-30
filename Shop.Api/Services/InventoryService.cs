using Shop.Api.DTOs.Inventory;
using Shop.Api.Entities;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;
using Shop.Api.Services.Interfaces;

namespace Shop.Api.Services;

public class InventoryService(
  IInventoryRepository inventoryRepository,
  IProductRepository productRepository
) : IInventoryService
{
  private static InventoryResponse MapInventoryResponse(Inventory inventory)
  {
    return new InventoryResponse(inventory.ProductId, inventory.Quantity, inventory.UpdatedAt);
  }

  public async Task<ServiceResult<InventoryResponse>> CreateAsync(
    CreateInventoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var productExists = await productRepository.ExistsByIdAsync(
      request.ProductId,
      cancellationToken
    );

    if (!productExists)
    {
      return ServiceResult<InventoryResponse>.Failure(
        "The specified product does not exist.",
        ServiceErrorCode.ProductNotFound
      );
    }

    var inventoryExists = await inventoryRepository.ExistsByProductIdAsync(
      request.ProductId,
      cancellationToken
    );

    if (inventoryExists)
    {
      return ServiceResult<InventoryResponse>.Failure(
        "Inventory for this product already exists.",
        ServiceErrorCode.InventoryAlreadyExists
      );
    }

    try
    {
      var newInventory = await inventoryRepository.CreateAsync(
        request.ProductId,
        request.Quantity,
        cancellationToken
      );

      return ServiceResult<InventoryResponse>.Success(MapInventoryResponse(newInventory));
    }
    catch (InventoryAlreadyExistsException)
    {
      return ServiceResult<InventoryResponse>.Failure(
        "Inventory for this product already exists.",
        ServiceErrorCode.InventoryAlreadyExists
      );
    }
    catch (InventoryProductNotFoundException)
    {
      return ServiceResult<InventoryResponse>.Failure(
        "The specified product does not exist.",
        ServiceErrorCode.ProductNotFound
      );
    }
  }

  public async Task<IReadOnlyList<InventoryResponse>> GetAllAsync(
    CancellationToken cancellationToken
  )
  {
    var inventories = await inventoryRepository.GetAllAsync(cancellationToken);

    return [.. inventories.Select(MapInventoryResponse)];
  }

  public async Task<InventoryResponse?> GetByProductIdAsync(
    int productId,
    CancellationToken cancellationToken
  )
  {
    var inventory = await inventoryRepository.GetByProductIdAsync(productId, cancellationToken);

    if (inventory is null)
    {
      return null;
    }
    return MapInventoryResponse(inventory);
  }

  public async Task<InventoryResponse?> UpdateAsync(
    int productId,
    UpdateInventoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var updateInventory = await inventoryRepository.UpdateQuantityAsync(
      productId,
      request.Quantity,
      cancellationToken
    );

    if (updateInventory is null)
    {
      return null;
    }
    return MapInventoryResponse(updateInventory);
  }

  public async Task<ServiceResult<bool>> DeleteAsync(
    int productId,
    CancellationToken cancellationToken
  )
  {
    var isDeleted = await inventoryRepository.DeleteAsync(productId, cancellationToken);

    if (!isDeleted)
    {
      return ServiceResult<bool>.Failure("Inventory not found", ServiceErrorCode.InventoryNotFound);
    }

    return ServiceResult<bool>.Success(true);
  }
}
