using Microsoft.AspNetCore.Mvc;
using Shop.Api.DTOs.Categories;
using Shop.Api.Services.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll(
    CancellationToken cancellationToken
  )
  {
    var categories = await categoryService.GetAllAsync(cancellationToken);

    return Ok(categories);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<CategoryResponse>> GetById(
    int id,
    CancellationToken cancellationToken
  )
  {
    var category = await categoryService.GetByIdAsync(id, cancellationToken);

    if (category is null)
    {
      return NotFound(new { message = $"category not found with id {id}" });
    }

    return Ok(category);
  }

  [HttpPost]
  public async Task<ActionResult<CategoryResponse>> Create(
    CreateCategoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var newCategory = await categoryService.CreateAsync(request, cancellationToken);

    return CreatedAtAction(
      actionName: nameof(GetById),
      routeValues: new { id = newCategory.Id },
      value: newCategory
    );
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<CategoryResponse>> Update(
    int id,
    UpdateCategoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var category = await categoryService.UpdateAsync(id, request, cancellationToken);

    return category is null ? NotFound() : Ok(category);
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
  {
    var result = await categoryService.DeleteAsync(id, cancellationToken);

    if (!result.IsSuccess)
    {
      return result.ErrorCode switch
      {
        Services.ServiceErrorCode.CategoryNotFound => Problem(
          title: "category not found",
          detail: result.Error,
          statusCode: StatusCodes.Status404NotFound
        ),
        Services.ServiceErrorCode.CategoryDeletionConflict => Problem(
          title: "category deletion conflict",
          detail: result.Error,
          statusCode: StatusCodes.Status409Conflict
        ),
        _ => Problem(
          title: "Unexpected Error",
          detail: result.Error,
          statusCode: StatusCodes.Status500InternalServerError
        ),
      };
    }

    return NoContent();
  }
}
