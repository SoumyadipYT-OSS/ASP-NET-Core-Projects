using System.Data.Odbc;

namespace CalcApi.Data;

public sealed class OdbcConnectionFactory(
    IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Database connection string is missing.");

    public OdbcConnection CreateConnection()
    {
        return new OdbcConnection(_connectionString);
    }
}