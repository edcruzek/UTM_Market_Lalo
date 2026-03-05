using System.Data;
using Microsoft.Data.SqlClient;
using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Infrastructure.Mappers;
using UTMMartek_Lalo.Infrastructure.Models.Data;
using UTMMartek_Lalo.Infrastructure.Persistence;

namespace UTMMartek_Lalo.Infrastructure.Repositories;

public sealed class CustomerRepository(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    public async Task<Customer?> GetByEmailAsync(string email)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT CustomerId, FullName, Email, IsActive FROM Customer WHERE Email = @Email", 
            (SqlConnection)connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT CustomerId, FullName, Email, IsActive FROM Customer WHERE CustomerId = @Id", 
            (SqlConnection)connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        var customers = new List<Customer>();
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "SELECT CustomerId, FullName, Email, IsActive FROM Customer", 
            (SqlConnection)connection);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            customers.Add(MapFromReader(reader).ToDomain());
        }

        return customers;
    }

    public async Task AddAsync(Customer customer)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(
            "INSERT INTO Customer (FullName, Email, IsActive) VALUES (@FullName, @Email, @IsActive); SELECT SCOPE_IDENTITY();", 
            (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);

        var id = await command.ExecuteScalarAsync();
        if (id != null)
        {
            customer.CustomerId = Convert.ToInt32(id);
        }
    }

    private static CustomerEntity MapFromReader(SqlDataReader reader)
    {
        return new CustomerEntity(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetBoolean(3)
        );
    }
}
