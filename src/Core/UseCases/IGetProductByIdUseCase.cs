using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific product by its identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the use case to find a product by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>The found Product or null if it doesn't exist.</returns>
    Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
