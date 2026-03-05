using System.Data;

namespace UTMMartek_Lalo.Infrastructure.Persistence;

/// <summary>
/// Defines a factory for managing database connections with a consistent lifecycle.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates and returns an opened database connection.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An open instance of IDbConnection.</returns>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
