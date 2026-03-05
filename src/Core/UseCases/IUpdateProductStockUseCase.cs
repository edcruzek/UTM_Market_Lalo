namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for specifically updating the stock levels of a product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the use case to modify the stock level of a product.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <param name="newStock">The new stock quantity.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(int id, int newStock, CancellationToken cancellationToken = default);
}
