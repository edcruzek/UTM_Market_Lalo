using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the ICreateSaleUseCase.
/// Now includes stock deduction logic for business integrity.
/// </summary>
public sealed class CreateSaleUseCaseImpl(
    ISaleRepository repository, 
    IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        if (!sale.Details.Any())
            throw new InvalidOperationException("A sale must have at least one detail.");

        // 1. Validate and Discount Stock
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.Product.ProductID, cancellationToken);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {detail.Product.ProductID} not found.");

            if (product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.Stock}, Requested: {detail.Quantity}");

            // Atomic stock update
            await productRepository.UpdateStockAsync(product.ProductID, product.Stock - detail.Quantity, cancellationToken);
        }

        // 2. Persist Sale
        return await repository.AddAsync(sale, cancellationToken);
    }
}
