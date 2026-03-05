using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Infrastructure.Models.Data;

namespace UTMMartek_Lalo.Infrastructure.Mappers;

public static class CustomerMapper
{
    public static Customer ToDomain(this CustomerEntity entity)
    {
        return new Customer
        {
            CustomerId = entity.CustomerId,
            FullName = entity.FullName,
            Email = entity.Email,
            IsActive = entity.IsActive
        };
    }

    public static CustomerEntity ToEntity(this Customer domain)
    {
        return new CustomerEntity(
            domain.CustomerId,
            domain.FullName,
            domain.Email,
            domain.IsActive
        );
    }
}
