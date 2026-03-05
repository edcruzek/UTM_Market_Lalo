using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace UTMMartek_Lalo.Infrastructure.Persistence;

/// <summary>
/// Implementation of IDbConnectionFactory using Microsoft.Data.SqlClient.
/// Optimized for .NET 10 and Native AOT.
/// </summary>
public sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private string ConnectionString
    {
        get => field;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(value));
            
            // Basic validation for SQL Server connection string
            if (!value.Contains("Data Source") && !value.Contains("Server") && !value.Contains("data source"))
                throw new ArgumentException("Invalid connection string format.", nameof(value));
                
            field = value;
        }
    } = options.Value.DefaultConnection;

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
