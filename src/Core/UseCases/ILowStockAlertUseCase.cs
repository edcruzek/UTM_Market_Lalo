using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Case of use for detecting products with critical inventory levels.
/// Returns IAsyncEnumerable to ensure memory efficiency and streaming.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Fetches all products whose stock is below or equal to the threshold.
    /// </summary>
    /// <param name="threshold">The critical stock level.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be cancelled.</param>
    /// <returns>An async stream of products with low stock.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default);
}
