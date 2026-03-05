using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the IUpdateSaleStatusUseCase.
/// </summary>
public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int id, SaleStatus newStatus, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Sale ID must be greater than zero.");

        var sale = await repository.GetByIdAsync(id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {id} not found.");

        // Domain logic: validation of status transition could be here or inside the Sale entity
        sale.Status = newStatus;

        await repository.UpdateAsync(sale, cancellationToken);
    }
}
