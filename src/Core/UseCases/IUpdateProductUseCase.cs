using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the use case to update product details.
    /// </summary>
    /// <param name="product">The product domain entity with updated information.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
