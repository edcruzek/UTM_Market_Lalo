using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Core.Repositories;
using UTMMartek_Lalo.Infrastructure.Mappers;
using UTMMartek_Lalo.Infrastructure.Models.Data;
using UTMMartek_Lalo.Infrastructure.Persistence;

namespace UTMMartek_Lalo.Infrastructure.Repositories;

/// <summary>
/// High-performance implementation of IProductRepository using Microsoft.Data.SqlClient.
/// Designed for .NET 10 Native AOT with manual mapping and zero reflection.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto", (SqlConnection)connection);
        
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto WHERE ProductoID = @ID", (SqlConnection)connection);
        command.Parameters.AddWithValue("@ID", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        var (sql, parameters) = BuildFilterQuery(filter);
        
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        foreach (var param in parameters) command.Parameters.Add(param);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "INSERT INTO Producto (Nombre, Marca, Precio, Stock, SKU) VALUES (@Nombre, @Marca, @Precio, @Stock, @SKU); SELECT SCOPE_IDENTITY();", 
            (SqlConnection)connection);

        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);
        command.Parameters.AddWithValue("@SKU", entity.SKU);

        // Update ID from DB
        var result = await command.ExecuteScalarAsync(cancellationToken);
        // Note: In a real scenario, we'd update the Product object if ID was not read-only or via a factory
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "UPDATE Producto SET Nombre = @Nombre, Marca = @Marca, Precio = @Precio, Stock = @Stock, SKU = @SKU WHERE ProductoID = @ID", 
            (SqlConnection)connection);

        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@ID", entity.ProductoID);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);
        command.Parameters.AddWithValue("@SKU", entity.SKU);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("UPDATE Producto SET Stock = @Stock WHERE ProductoID = @ID", (SqlConnection)connection);
        command.Parameters.AddWithValue("@ID", id);
        command.Parameters.AddWithValue("@Stock", newStock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Manual mapping from SqlDataReader to ProductoEntity for Native AOT safety.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(0), // ProductoID
            reader.GetString(1) // SKU
        )
        {
            Nombre = reader.GetString(2),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }

    private static (string Sql, List<SqlParameter> Parameters) BuildFilterQuery(ProductFilter filter)
    {
        var sql = "SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto WHERE 1=1";
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql += " AND SKU LIKE @SKU";
            parameters.Add(new SqlParameter("@SKU", $"%{filter.SKU}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql += " AND Nombre LIKE @Name";
            parameters.Add(new SqlParameter("@Name", $"%{filter.Name}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sql += " AND Marca LIKE @Brand";
            parameters.Add(new SqlParameter("@Brand", $"%{filter.Brand}%"));
        }
        if (filter.MinPrice.HasValue)
        {
            sql += " AND Precio >= @MinPrice";
            parameters.Add(new SqlParameter("@MinPrice", filter.MinPrice.Value));
        }
        if (filter.MaxPrice.HasValue)
        {
            sql += " AND Precio <= @MaxPrice";
            parameters.Add(new SqlParameter("@MaxPrice", filter.MaxPrice.Value));
        }
        if (filter.OnlyWithStock == true)
        {
            sql += " AND Stock > 0";
        }

        return (sql, parameters);
    }
}
