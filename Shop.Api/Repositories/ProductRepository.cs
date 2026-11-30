using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using Shop.Api.Data;
using Shop.Api.Entities;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;

namespace Shop.Api.Repositories;

public class ProductRepository(SqlConnectionFactory connectionFactory) : IProductRepository
{
  private static Product MapProduct(SqlDataReader reader)
  {
    return new Product
    {
      Id = reader.GetInt32(0),
      Name = reader.GetString(1),
      Description = reader.IsDBNull(2) ? null : reader.GetString(2),
      Price = reader.GetDecimal(3),
      CategoryId = reader.GetInt32(4),
      SKU = reader.GetString(5),
      IsActive = reader.GetBoolean(6),
      CreatedAt = reader.GetDateTime(7),
      UpdatedAt = reader.GetDateTime(8),
    };
  }

  public async Task<Product> CreateAsync(
    string name,
    string? description,
    decimal price,
    int categoryId,
    string sku,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      INSERT INTO Products (Name, Description, Price, CategoryId, SKU)
      OUTPUT
      INSERTED.Id,
      INSERTED.Name,
      INSERTED.Description,
      INSERTED.Price,
      INSERTED.CategoryId,
      INSERTED.SKU,
      INSERTED.IsActive,
      INSERTED.CreatedAt,
      INSERTED.UpdatedAt
      VALUES (@name, @description, @price, @categoryId, @sku);
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;
    command.Parameters.Add("@description", SqlDbType.NVarChar, -1).Value =
      (object?)description ?? DBNull.Value;
    var priceParameter = command.Parameters.Add("@price", SqlDbType.Decimal);
    priceParameter.Precision = 18;
    priceParameter.Scale = 2;
    priceParameter.Value = price;
    command.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId;
    command.Parameters.Add("@sku", SqlDbType.NVarChar, 50).Value = sku;

    try
    {
      await using var reader = await command.ExecuteReaderAsync(cancellationToken);

      if (!await reader.ReadAsync(cancellationToken))
      {
        throw new InvalidOperationException("The inserted product was not returned.");
      }

      return MapProduct(reader);
    }
    catch (SqlException exception)
    {
      if (exception.Number is 2601 or 2627)
      {
        throw new DuplicateSkuException();
      }
      throw;
    }
  }

  public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    var products = new List<Product>();
    const string sql = """
      SELECT
      Id,
      Name,
      Description,
      Price,
      CategoryId,
      SKU,
      IsActive,
      CreatedAt,
      UpdatedAt
      FROM Products
      ORDER BY Id;
      """;

    await using var command = new SqlCommand(sql, connection);

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    while (await reader.ReadAsync(cancellationToken))
    {
      products.Add(MapProduct(reader));
    }

    return products;
  }

  public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT
      Id,
      Name,
      Description,
      Price,
      CategoryId,
      SKU,
      IsActive,
      CreatedAt,
      UpdatedAt
      FROM Products
      WHERE Id = @id;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }

    return MapProduct(reader);
  }

  public async Task<Product?> UpdateAsync(
    int id,
    string Name,
    string? Description,
    decimal Price,
    int CategoryId,
    string SKU,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      UPDATE Products
      SET Name = @name,
      Description = @description,
      Price = @price,
      CategoryId = @categoryId,
      SKU = @SKU,
      UpdatedAt = SYSUTCDATETIME()
      OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Description, INSERTED.Price, 
      INSERTED.CategoryId, INSERTED.SKU, INSERTED.IsActive, INSERTED.CreatedAt, INSERTED.UpdatedAt
      WHERE Id = @id;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
    command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = Name;
    command.Parameters.Add("@description", SqlDbType.NVarChar, -1).Value =
      (object?)Description ?? DBNull.Value;
    command.Parameters.Add("@categoryId", SqlDbType.Int).Value = CategoryId;
    command.Parameters.Add("@SKU", SqlDbType.NVarChar, 50).Value = SKU;
    var priceParameter = command.Parameters.Add("@price", SqlDbType.Decimal);
    priceParameter.Scale = 2;
    priceParameter.Precision = 18;
    priceParameter.Value = Price;

    try
    {
      await using var reader = await command.ExecuteReaderAsync(cancellationToken);

      if (!await reader.ReadAsync(cancellationToken))
      {
        return null;
      }

      return MapProduct(reader);
    }
    catch (SqlException exception) when (exception.Number is 2601 or 2627)
    {
      throw new DuplicateSkuException();
    }
  }

  public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      DELETE FROM Products
      WHERE Id = @id
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

    try
    {
      var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

      return affectedRows > 0;
    }
    //? SQL Server error 547 represents a foreign-key constraint violation
    catch (SqlException ex) when (ex.Number == 547)
    {
      throw new ProductDeletionConflictException(ex);
    }
  }

  public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT CASE
      WHEN EXISTS (
          SELECT 1
          FROM Products
          WHERE SKU = @sku
      )
      THEN 1
      ELSE 0
      END;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@sku", SqlDbType.NVarChar, 50).Value = sku;

    var result = await command.ExecuteScalarAsync(cancellationToken);

    return Convert.ToBoolean(result);
  }

  public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT CASE
      WHEN EXISTS (
          SELECT 1
          FROM Products
          WHERE Id = @id
      )
      THEN 1
      ELSE 0
      END;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

    var result = await command.ExecuteScalarAsync(cancellationToken);

    return Convert.ToBoolean(result);
  }

  public async Task<bool> ExistsBySkuAsync(
    string sku,
    int excludedProductId,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT CASE
      WHEN EXISTS (
          SELECT 1
          FROM Products
          WHERE SKU = @sku
            AND Id <> @excludedProductId
      )
      THEN 1
      ELSE 0
      END;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@sku", SqlDbType.NVarChar, 50).Value = sku;
    command.Parameters.Add("@excludedProductId", SqlDbType.Int).Value = excludedProductId;

    var result = await command.ExecuteScalarAsync(cancellationToken);

    return Convert.ToBoolean(result);
  }
}
