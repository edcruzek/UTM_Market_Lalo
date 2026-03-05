using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the IUpdateProductUseCase.
/// </summary>
public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        // Ensure product exists
        var existing = await repository.GetByIdAsync(product.ProductID, cancellationToken);
        if (existing is null)
            throw new KeyNotFoundException($"Product with ID {product.ProductID} not found.");

        await repository.UpdateAsync(product, cancellationToken);
    }
}
