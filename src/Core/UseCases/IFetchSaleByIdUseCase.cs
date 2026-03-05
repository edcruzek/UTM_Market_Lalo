using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for fetching a specific sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a single sale.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>The found Sale domain entity or null if not found.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
