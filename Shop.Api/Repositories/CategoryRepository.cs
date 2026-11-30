using System.Data;
using Microsoft.Data.SqlClient;
using Shop.Api.Data;
using Shop.Api.Entities;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;

namespace Shop.Api.Repositories;

public class CategoryRepository(SqlConnectionFactory connectionFactory) : ICategoryRepository
{
  public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken)
  {
    var categories = new List<Category>();

    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT Id, Name, Description, CreatedAt
      FROM Categories
      ORDER BY Id;
      """;

    await using var command = new SqlCommand(sql, connection);

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    while (await reader.ReadAsync(cancellationToken))
    {
      var category = new Category
      {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Description = reader.IsDBNull(2) ? null : reader.GetString(2),
        CreatedAt = reader.GetDateTime(3),
      };

      categories.Add(category);
    }

    return categories;
  }

  public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT Id, Name, Description, CreatedAt
      FROM Categories
      WHERE Id = @id;
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (await reader.ReadAsync(cancellationToken))
    {
      return new Category
      {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Description = reader.IsDBNull(2) ? null : reader.GetString(2),
        CreatedAt = reader.GetDateTime(3),
      };
    }

    return null;
  }

  public async Task<Category> CreateAsync(
    string name,
    string? description,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      INSERT INTO Categories (Name, Description)
      OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Description, INSERTED.CreatedAt
      VALUES (@name, @description);
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;

    command.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value =
      (object?)description ?? DBNull.Value;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (!await reader.ReadAsync(cancellationToken))
    {
      throw new InvalidOperationException("The category was inserted, but no result was returned.");
    }

    return new Category
    {
      Id = reader.GetInt32(0),
      Name = reader.GetString(1),
      Description = reader.IsDBNull(2) ? null : reader.GetString(2),
      CreatedAt = reader.GetDateTime(3),
    };
  }

  public async Task<Category?> UpdateAsync(
    int id,
    string name,
    string? description,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      UPDATE Categories
      SET Name = @name,
          Description = @description
      OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Description, INSERTED.CreatedAt
      WHERE Id = @id;
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
    command.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value =
      (object?)description ?? DBNull.Value;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }

    return new Category
    {
      Id = reader.GetInt32(0),
      Name = reader.GetString(1),
      Description = reader.IsDBNull(2) ? null : reader.GetString(2),
      CreatedAt = reader.GetDateTime(3),
    };
  }

  public async Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT CASE
      WHEN EXISTS (
          SELECT 1
          FROM Categories
          WHERE Id = @categoryId
      )
      THEN 1
      ELSE 0
      END;
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId;

    var result = await command.ExecuteScalarAsync(cancellationToken);

    return Convert.ToBoolean(result);
  }

  public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      DELETE FROM Categories
      WHERE Id = @id
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

    try
    {
      var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

      return affectedRows > 0;
    }
    catch (SqlException ex) when (ex.Number == 547)
    {
      throw new CategoryDeletionConflictException(ex);
    }
  }
}
