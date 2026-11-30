using System.Data;
using Microsoft.Data.SqlClient;
using Shop.Api.Data;
using Shop.Api.Entities;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;

namespace Shop.Api.Repositories;

public class InventoryRepository(SqlConnectionFactory connectionFactory) : IInventoryRepository
{
  private static Inventory MapInventory(SqlDataReader reader)
  {
    return new Inventory
    {
      ProductId = reader.GetInt32(0),
      Quantity = reader.GetInt32(1),
      UpdatedAt = reader.GetDateTime(2),
    };
  }

  public async Task<Inventory> CreateAsync(
    int productId,
    int quantity,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      INSERT INTO Inventory (ProductId, Quantity)
      OUTPUT INSERTED.ProductId, INSERTED.Quantity, INSERTED.UpdatedAt
      VALUES(@productId, @quantity)
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
    command.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;

    try
    {
      await using var reader = await command.ExecuteReaderAsync(cancellationToken);

      if (!await reader.ReadAsync(cancellationToken))
      {
        throw new InvalidOperationException("Inventory record was not returned after creation.");
      }

      return MapInventory(reader);
    }
    catch (SqlException exception) when (exception.Number is 2601 or 2627)
    {
      throw new InventoryAlreadyExistsException();
    }
    catch (SqlException exception) when (exception.Number == 547)
    {
      throw new InventoryProductNotFoundException();
    }
  }

  public async Task<IReadOnlyList<Inventory>> GetAllAsync(CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT ProductId, Quantity, UpdatedAt
      FROM Inventory
      """;

    var inventories = new List<Inventory>();

    await using var command = new SqlCommand(sql, connection);

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    while (await reader.ReadAsync(cancellationToken))
    {
      inventories.Add(MapInventory(reader));
    }

    return inventories;
  }

  public async Task<Inventory?> GetByProductIdAsync(
    int productId,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT ProductId, Quantity, UpdatedAt
      FROM Inventory
      WHERE ProductId = @productId
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }

    return MapInventory(reader);
  }

  public async Task<Inventory?> UpdateQuantityAsync(
    int productId,
    int quantity,
    CancellationToken cancellationToken
  )
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      UPDATE Inventory
      SET Quantity = @quantity,
      UpdatedAt = SYSUTCDATETIME()
      OUTPUT INSERTED.ProductId, INSERTED.Quantity, INSERTED.UpdatedAt
      WHERE ProductId = @productId;
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
    command.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;

    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }
    return MapInventory(reader);
  }

  public async Task<bool> ExistsByProductIdAsync(int productId, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      SELECT CASE
      WHEN EXISTS (
          SELECT 1
          FROM Inventory
          WHERE ProductId = @productId
      )
      THEN 1
      ELSE 0
      END;
      """;

    await using var command = new SqlCommand(sql, connection);

    command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;

    var result = await command.ExecuteScalarAsync(cancellationToken);

    return Convert.ToBoolean(result);
  }

  public async Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken)
  {
    await using var connection = connectionFactory.CreateConnection();
    await connection.OpenAsync(cancellationToken);

    const string sql = """
      DELETE FROM Inventory
      WHERE ProductId = @productId
      """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;

    var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

    return affectedRows > 0;
  }
}
