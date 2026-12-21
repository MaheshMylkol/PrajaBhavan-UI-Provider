using Microsoft.Data.SqlClient;

namespace PrajaBhavan.Api.Database;
public sealed class DbConnectionFactory
{
    private readonly string _connectionString;
    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
    }
    public SqlConnection CreateConnection() => new(_connectionString);
}