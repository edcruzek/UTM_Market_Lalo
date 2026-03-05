using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the IUpdateProductStockUseCase.
/// </summary>
public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Product ID must be greater than zero.");
        if (newStock < 0) throw new ArgumentOutOfRangeException(nameof(newStock), "Stock cannot be negative.");

        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            throw new KeyNotFoundException($"Product with ID {id} not found.");

        await repository.UpdateStockAsync(id, newStock, cancellationToken);
    }
}
