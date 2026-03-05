using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

public sealed class GetAllCustomersUseCaseImpl(ICustomerRepository repository) : IGetAllCustomersUseCase
{
    public Task<IEnumerable<Customer>> ExecuteAsync() => repository.GetAllAsync();
}
