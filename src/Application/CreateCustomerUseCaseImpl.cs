using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Core.UseCases;

namespace UTMMartek_Lalo.Application;

public sealed class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public async Task<Customer> ExecuteAsync(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        
        var existing = await repository.GetByEmailAsync(customer.Email);
        if (existing != null)
            throw new InvalidOperationException($"A customer with email {customer.Email} already exists.");

        await repository.AddAsync(customer);
        return customer;
    }
}
