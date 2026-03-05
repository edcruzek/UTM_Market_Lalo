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
/// High-performance implementation of ISaleRepository using Microsoft.Data.SqlClient.
/// Designed for .NET 10 Native AOT with manual mapping and zero reflection.
/// </summary>
public sealed class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        // We fetch sales without details for the stream, as loading all details for all sales 
        // in a single stream might be expensive. Detailed views should use GetById.
        // However, the domain model Sale has a List<SaleDetail>. 
        // For a true stream, we'd need a more complex join or a simplified model.
        // Here we'll return sales with empty details for the list view.
        
        using var command = new SqlCommand(
            "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta ORDER BY FechaVenta DESC", 
            (SqlConnection)connection);
        
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapSaleFromReader(reader);
            yield return entity.ToDomain([], new Dictionary<int, Product>());
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        // 1. Fetch Sale Header
        VentaEntity? saleEntity = null;
        using (var command = new SqlCommand(
            "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE VentaID = @ID", 
            (SqlConnection)connection))
        {
            command.Parameters.AddWithValue("@ID", id);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                saleEntity = MapSaleFromReader(reader);
            }
        }

        if (saleEntity == null) return null;

        // 2. Fetch Sale Details
        var details = new List<DetalleVentaEntity>();
        using (var command = new SqlCommand(
            "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID = @ID", 
            (SqlConnection)connection))
        {
            command.Parameters.AddWithValue("@ID", id);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                details.Add(MapDetailFromReader(reader));
            }
        }

        // 3. Fetch Products for Lookup
        var productIds = details.Select(d => d.ProductoID).Distinct().ToList();
        var productLookup = new Dictionary<int, Product>();
        
        if (productIds.Count > 0)
        {
            var idsParam = string.Join(",", productIds);
            using var command = new SqlCommand(
                $"SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM Producto WHERE ProductoID IN ({idsParam})", 
                (SqlConnection)connection);
            
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var p = MapProductFromReader(reader).ToDomain();
                productLookup[p.ProductID] = p;
            }
        }

        return saleEntity.ToDomain(details, productLookup);
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        var (sql, parameters) = BuildFilterQuery(filter);
        
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        foreach (var param in parameters) command.Parameters.Add(param);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapSaleFromReader(reader);
            yield return entity.ToDomain([], new Dictionary<int, Product>());
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            var (saleEntity, detailEntities) = sale.ToEntity();

            // 1. Insert Venta
            int newSaleId;
            using (var command = new SqlCommand(
                "INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus) " +
                "VALUES (@Folio, @FechaVenta, @TotalArticulos, @TotalVenta, @Estatus); " +
                "SELECT SCOPE_IDENTITY();", 
                connection, transaction))
            {
                command.Parameters.AddWithValue("@Folio", saleEntity.Folio);
                command.Parameters.AddWithValue("@FechaVenta", saleEntity.FechaVenta);
                command.Parameters.AddWithValue("@TotalArticulos", saleEntity.TotalArticulos);
                command.Parameters.AddWithValue("@TotalVenta", saleEntity.TotalVenta);
                command.Parameters.AddWithValue("@Estatus", saleEntity.Estatus);

                newSaleId = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            }

            // 2. Insert Details
            foreach (var detail in detailEntities)
            {
                using var command = new SqlCommand(
                    "INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle) " +
                    "VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle)", 
                    connection, transaction);
                
                command.Parameters.AddWithValue("@VentaID", newSaleId);
                command.Parameters.AddWithValue("@ProductoID", detail.ProductoID);
                command.Parameters.AddWithValue("@PrecioUnitario", detail.PrecioUnitario);
                command.Parameters.AddWithValue("@Cantidad", detail.Cantidad);
                command.Parameters.AddWithValue("@TotalDetalle", detail.TotalDetalle);

                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Re-fetch to return fully hydrated with IDs
            return (await GetByIdAsync(newSaleId, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        var (saleEntity, _) = sale.ToEntity();

        using var command = new SqlCommand(
            "UPDATE Venta SET Estatus = @Estatus WHERE VentaID = @ID", 
            (SqlConnection)connection);

        command.Parameters.AddWithValue("@ID", saleEntity.VentaID);
        command.Parameters.AddWithValue("@Estatus", saleEntity.Estatus);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    #region Manual Mappers

    private static VentaEntity MapSaleFromReader(SqlDataReader reader)
    {
        return new VentaEntity(
            reader.GetInt32(0), // VentaID
            reader.GetString(1) // Folio
        )
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static DetalleVentaEntity MapDetailFromReader(SqlDataReader reader)
    {
        return new DetalleVentaEntity(
            reader.GetInt32(0), // DetalleID
            reader.GetInt32(1), // VentaID
            reader.GetInt32(2)  // ProductoID
        )
        {
            PrecioUnitario = reader.GetDecimal(3),
            Cantidad = reader.GetInt32(4),
            TotalDetalle = reader.GetDecimal(5)
        };
    }

    private static ProductoEntity MapProductFromReader(SqlDataReader reader)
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

    #endregion

    private static (string Sql, List<SqlParameter> Parameters) BuildFilterQuery(SaleFilter filter)
    {
        var sql = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE 1=1";
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sql += " AND Folio LIKE @Folio";
            parameters.Add(new SqlParameter("@Folio", $"%{filter.Folio}%"));
        }
        if (filter.Status.HasValue)
        {
            sql += " AND Estatus = @Status";
            parameters.Add(new SqlParameter("@Status", (byte)filter.Status.Value));
        }
        if (filter.StartDate.HasValue)
        {
            sql += " AND FechaVenta >= @StartDate";
            parameters.Add(new SqlParameter("@StartDate", filter.StartDate.Value));
        }
        if (filter.EndDate.HasValue)
        {
            sql += " AND FechaVenta <= @EndDate";
            parameters.Add(new SqlParameter("@EndDate", filter.EndDate.Value));
        }

        sql += " ORDER BY FechaVenta DESC";

        return (sql, parameters);
    }
}
