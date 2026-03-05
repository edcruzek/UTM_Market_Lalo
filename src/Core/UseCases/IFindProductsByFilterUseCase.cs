using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for searching products based on dynamic criteria.
/// </summary>
public interface IFindProductsByFilterUseCase
{
    /// <summary>
    /// Executes the use case to stream products that match the given filter.
    /// </summary>
    /// <param name="filter">The criteria object for filtering products.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A stream of Product domain entities matching the filter.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
