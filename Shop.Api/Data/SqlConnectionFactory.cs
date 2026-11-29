using Microsoft.Data.SqlClient;

namespace Shop.Api.Data;

public class SqlConnectionFactory
{
  private readonly string _connectionString;

  public SqlConnectionFactory(IConfiguration configuration)
  {
    _connectionString =
      configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException(
        "The 'DefaultConnection' connection string is not configured."
      );
    if (string.IsNullOrWhiteSpace(_connectionString))
    {
      throw new InvalidOperationException(
        "The 'DefaultConnection' connection string cannot be empty."
      );
    }
  }

  public SqlConnection CreateConnection()
  {
    return new SqlConnection(_connectionString);
  }
}
