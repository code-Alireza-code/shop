namespace Shop.Api.Services;

using Shop.Api.DTOs.Categories;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;
using Shop.Api.Services.Interfaces;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
  public async Task<CategoryResponse> CreateAsync(
    CreateCategoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var newCategory = await categoryRepository.CreateAsync(
      request.Name,
      request.Description,
      cancellationToken
    );

    return new CategoryResponse(
      newCategory.Id,
      newCategory.Name,
      newCategory.Description,
      newCategory.CreatedAt
    );
  }

  public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
    CancellationToken cancellationToken
  )
  {
    var categories = await categoryRepository.GetAllAsync(cancellationToken);

    return
    [
      .. categories.Select(category => new CategoryResponse(
        category.Id,
        category.Name,
        category.Description,
        category.CreatedAt
      )),
    ];
  }

  public async Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    var category = await categoryRepository.GetByIdAsync(id, cancellationToken);

    if (category is null)
    {
      return null;
    }

    return new CategoryResponse(
      category.Id,
      category.Name,
      category.Description,
      category.CreatedAt
    );
  }

  public async Task<CategoryResponse?> UpdateAsync(
    int id,
    UpdateCategoryRequest request,
    CancellationToken cancellationToken
  )
  {
    var category = await categoryRepository.UpdateAsync(
      id,
      request.Name,
      request.Description,
      cancellationToken
    );

    if (category is null)
    {
      return null;
    }

    return new CategoryResponse(
      category.Id,
      category.Name,
      category.Description,
      category.CreatedAt
    );
  }

  public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
  {
    try
    {
      var isDeleted = await categoryRepository.DeleteAsync(id, cancellationToken);

      if (!isDeleted)
      {
        return ServiceResult<bool>.Failure(
          "the specified category not found",
          ServiceErrorCode.CategoryNotFound
        );
      }

      return ServiceResult<bool>.Success(isDeleted);
    }
    catch (CategoryDeletionConflictException ex)
    {
      return ServiceResult<bool>.Failure(ex.Message, ServiceErrorCode.CategoryDeletionConflict);
    }
  }
}
