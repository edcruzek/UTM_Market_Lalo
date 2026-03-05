using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

public interface IGetCustomerByIdUseCase
{
    Task<Customer?> ExecuteAsync(int id);
}
