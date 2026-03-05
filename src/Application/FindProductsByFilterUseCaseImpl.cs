using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

/// <summary>
/// Implementation of the IFindProductsByFilterUseCase.
/// </summary>
public sealed class FindProductsByFilterUseCaseImpl(IProductRepository repository) : IFindProductsByFilterUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return repository.FindAsync(filter, cancellationToken);
    }
}
