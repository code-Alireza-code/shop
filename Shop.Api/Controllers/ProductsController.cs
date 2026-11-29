using Microsoft.AspNetCore.Mvc;
using Shop.Api.DTOs.Products;
using Shop.Api.Services;
using Shop.Api.Services.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(
    CancellationToken cancellationToken
  )
  {
    return Ok(await productService.GetAllAsync(cancellationToken));
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<ProductResponse>> GetById(
    int id,
    CancellationToken cancellationToken
  )
  {
    var product = await productService.GetByIdAsync(id, cancellationToken);

    if (product is null)
    {
      return NotFound();
    }

    return Ok(product);
  }

  [HttpPost]
  public async Task<ActionResult<ProductResponse>> Create(
    CreateProductRequest request,
    CancellationToken cancellationToken
  )
  {
    var result = await productService.CreateAsync(request, cancellationToken);

    if (!result.IsSuccess)
      return result.ErrorCode switch
      {
        ServiceErrorCode.CategoryNotFound => (ActionResult<ProductResponse>)
          Problem(
            title: "Invalid Category",
            detail: result.Error,
            statusCode: StatusCodes.Status400BadRequest
          ),

        ServiceErrorCode.DuplicateSku => (ActionResult<ProductResponse>)
          Problem(
            title: "Duplicate SKU",
            detail: result.Error,
            statusCode: StatusCodes.Status409Conflict
          ),

        _ => (ActionResult<ProductResponse>)
          Problem(
            title: "Unexpected Error",
            detail: result.Error,
            statusCode: StatusCodes.Status500InternalServerError
          ),
      };

    var product = result.Value!;

    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<ProductResponse>> Update(
    int id,
    UpdateProductRequest request,
    CancellationToken cancellationToken
  )
  {
    var updateResult = await productService.UpdateAsync(
      id,
      request.Name,
      request.Description,
      request.Price,
      request.CategoryId,
      request.SKU,
      cancellationToken
    );

    if (!updateResult.IsSuccess)
    {
      return updateResult.ErrorCode switch
      {
        Services.ServiceErrorCode.ProductNotFound => (ActionResult<ProductResponse>)
          Problem(
            title: "Product not found",
            detail: updateResult.Error,
            statusCode: StatusCodes.Status404NotFound
          ),
        Services.ServiceErrorCode.CategoryNotFound => (ActionResult<ProductResponse>)
          Problem(
            title: "Category not found",
            detail: updateResult.Error,
            statusCode: StatusCodes.Status400BadRequest
          ),
        Services.ServiceErrorCode.DuplicateSku => (ActionResult<ProductResponse>)
          Problem(
            title: "Duplicate SKU",
            detail: updateResult.Error,
            statusCode: StatusCodes.Status409Conflict
          ),
        _ => (ActionResult<ProductResponse>)
          Problem(
            title: "Unexpected error",
            detail: updateResult.Error,
            statusCode: StatusCodes.Status500InternalServerError
          ),
      };
    }

    return Ok(updateResult.Value);
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
  {
    var deleteResult = await productService.DeleteAsync(id, cancellationToken);

    if (!deleteResult.IsSuccess)
    {
      return deleteResult.ErrorCode switch
      {
        ServiceErrorCode.ProductNotFound => Problem(
          title: "product not found",
          detail: deleteResult.Error,
          statusCode: StatusCodes.Status404NotFound
        ),
        ServiceErrorCode.ProductDeletionConflict => Problem(
          title: "product delete conflict",
          detail: deleteResult.Error,
          statusCode: StatusCodes.Status409Conflict
        ),
        _ => Problem(
          title: "Unexpected Error",
          detail: "An unexpected error occurred.",
          statusCode: StatusCodes.Status500InternalServerError
        ),
      };
    }

    return NoContent();
  }
}
