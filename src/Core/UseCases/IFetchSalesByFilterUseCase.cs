using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for searching sales based on domain-defined criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the use case to retrieve sales matching the provided filter.
    /// </summary>
    /// <param name="filter">The criteria object containing search parameters.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>An IAsyncEnumerable of matching Sale domain entities.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
