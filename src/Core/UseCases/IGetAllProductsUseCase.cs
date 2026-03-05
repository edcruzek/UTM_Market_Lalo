using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for retrieving all products in the system.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the use case to stream all available products.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A stream of Product domain entities.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}
