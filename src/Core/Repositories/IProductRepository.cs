using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.Repositories;

/// <summary>
/// Repository contract for managing 'Product' entities.
/// Designed for Clean Architecture and .NET 10 Native AOT compatibility.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Streams all products from the persistence layer.
    /// </summary>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a product by its unique identifier.
    /// </summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for products matching the specified filter criteria.
    /// </summary>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new product to the persistence layer.
    /// </summary>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product's information.
    /// </summary>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically updates only the stock level of a specific product.
    /// </summary>
    Task UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default);
}
