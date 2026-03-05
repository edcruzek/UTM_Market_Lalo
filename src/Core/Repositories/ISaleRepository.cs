using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.Repositories;

/// <summary>
/// Repository contract for managing 'Sale' aggregates.
/// Pure abstraction for Clean Architecture, optimized for .NET 10 and Native AOT.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Streams all sales from the persistence layer using IAsyncEnumerable.
    /// This allows for processing data without loading the entire set into memory,
    /// ideal for console applications handling large transaction volumes.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A stream of Sale domain entities.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single Sale by its unique database identifier, including all its details.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>The found Sale domain entity or null if not found.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales matching the specified criteria defined in SaleFilter.
    /// Avoids generic expressions to maintain compatibility with Native AOT interceptors.
    /// </summary>
    /// <param name="filter">The criteria object for filtering results.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A stream of Sale domain entities that match the filter.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new Sale aggregate into the database.
    /// The returned Sale object will contain its generated identity and folio.
    /// </summary>
    /// <param name="sale">The Sale domain entity to add.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>The persisted Sale aggregate with its database-generated identity.</returns>
    /// <exception cref="ArgumentNullException">Thrown when sale is null.</exception>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing Sale aggregate, including its status and details.
    /// Performs an atomic update of the entire aggregate root state.
    /// </summary>
    /// <param name="sale">The Sale domain entity to update.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when sale is null.</exception>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
