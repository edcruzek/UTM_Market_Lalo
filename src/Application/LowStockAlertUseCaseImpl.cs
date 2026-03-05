using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the Low Stock Alert Use Case.
/// Uses IAsyncEnumerable for streaming and memory efficiency.
/// Compatible with Native AOT and C# 14 features like Primary Constructors.
/// </summary>
public class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    /// <inheritdoc />
    public async IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default)
    {
        // Streams products from the repository and filters them by stock level.
        // This avoids loading the entire product list into memory.
        await foreach (var product in productRepository.GetAllAsync(cancellationToken))
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
