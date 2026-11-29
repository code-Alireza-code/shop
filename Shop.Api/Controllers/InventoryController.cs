using Microsoft.AspNetCore.Mvc;
using Shop.Api.DTOs.Inventory;
using Shop.Api.Services.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<InventoryResponse>>> GetAll(
    CancellationToken cancellationToken
  )
  {
    var inventories = await inventoryService.GetAllAsync(cancellationToken);

    return Ok(inventories);
  }

  [HttpGet("{productId:int}")]
  public async Task<ActionResult<InventoryResponse>> GetByProductId(
    int productId,
    CancellationToken cancellationToken
  )
  {
    var inventory = await inventoryService.GetByProductIdAsync(productId, cancellationToken);

    return inventory is null ? NotFound() : Ok(inventory);
  }

  [HttpPost]
  public async Task<ActionResult<InventoryResponse>> Create(
    CreateInventoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var result = await inventoryService.CreateAsync(request, cancellationToken);

    if (!result.IsSuccess)
    {
      return result.ErrorCode switch
      {
        Services.ServiceErrorCode.ProductNotFound => (ActionResult<InventoryResponse>)
          Problem(
            title: "Product Not Found",
            detail: result.Error,
            statusCode: StatusCodes.Status400BadRequest
          ),
        Services.ServiceErrorCode.InventoryAlreadyExists => (ActionResult<InventoryResponse>)
          Problem(
            title: "Inventory Already Exists",
            detail: result.Error,
            statusCode: StatusCodes.Status409Conflict
          ),
        _ => (ActionResult<InventoryResponse>)
          Problem(title: "Unexpected Error", statusCode: StatusCodes.Status500InternalServerError),
      };
    }

    return CreatedAtAction(
      nameof(GetByProductId),
      new { productId = result!.Value!.ProductId },
      result.Value
    );
  }

  [HttpPut("{productId:int}")]
  public async Task<ActionResult<InventoryResponse>> Update(
    int productId,
    UpdateInventoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var updatedProduct = await inventoryService.UpdateAsync(productId, request, cancellationToken);

    return updatedProduct is null ? NotFound() : Ok(updatedProduct);
  }

  [HttpDelete("{productId:int}")]
  public async Task<IActionResult> Delete(int productId, CancellationToken cancellationToken)
  {
    var result = await inventoryService.DeleteAsync(productId, cancellationToken);

    if (!result.IsSuccess)
    {
      if (result.ErrorCode == Services.ServiceErrorCode.InventoryNotFound)
      {
        return Problem(
          title: "Inventory not found",
          detail: result.Error,
          statusCode: StatusCodes.Status404NotFound
        );
      }
      return Problem(
        title: "Unexpected Error",
        detail: result.Error,
        statusCode: StatusCodes.Status500InternalServerError
      );
    }
    return NoContent();
  }
}
