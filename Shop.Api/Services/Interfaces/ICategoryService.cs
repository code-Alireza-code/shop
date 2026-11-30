using Shop.Api.DTOs.Categories;

namespace Shop.Api.Services.Interfaces;

public interface ICategoryService
{
  Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken);

  Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

  Task<CategoryResponse> CreateAsync(
    CreateCategoryRequest request,
    CancellationToken cancellationToken
  );

  Task<CategoryResponse?> UpdateAsync(
    int id,
    UpdateCategoryRequest request,
    CancellationToken cancellationToken
  );

  Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken);
}
