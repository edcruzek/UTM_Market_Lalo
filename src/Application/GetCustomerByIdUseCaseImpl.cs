using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

public sealed class GetCustomerByIdUseCaseImpl(ICustomerRepository repository) : IGetCustomerByIdUseCase
{
    public Task<Customer?> ExecuteAsync(int id) => repository.GetByIdAsync(id);
}
