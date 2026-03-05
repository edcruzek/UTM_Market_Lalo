using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

public interface IGetAllCustomersUseCase
{
    Task<IEnumerable<Customer>> ExecuteAsync();
}
