using Shop.Api.Entities;

namespace Shop.Api.Repositories.Interfaces;

public interface ICategoryRepository
{
  Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken);

  Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken);

  Task<Category> CreateAsync(string name, string? description, CancellationToken cancellationToken);

  Task<Category?> UpdateAsync(
    int id,
    string name,
    string? description,
    CancellationToken cancellationToken
  );

  Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken);

  Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
