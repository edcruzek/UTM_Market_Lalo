using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

public interface ICreateCustomerUseCase
{
    Task<Customer> ExecuteAsync(Customer customer);
}
