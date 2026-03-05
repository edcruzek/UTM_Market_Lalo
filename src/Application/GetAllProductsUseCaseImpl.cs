using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the IGetAllProductsUseCase.
/// Uses primary constructor for IProductRepository injection.
/// </summary>
public sealed class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }
}
