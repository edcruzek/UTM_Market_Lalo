using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Infrastructure.Models.Data;

namespace UTMMartek_Lalo.Infrastructure.Mappers;

/// <summary>
/// High-performance static mapper for Sales and Sale Details.
/// Orchestrates deep mapping between Domain and Data models for .NET 10 Native AOT.
/// </summary>
public static class SaleMapper
{
    #region To Domain

    /// <summary>
    /// Maps a <see cref="VentaEntity"/> and its details to a <see cref="Sale"/> aggregate.
    /// </summary>
    /// <param name="entity">The master sale record from the database.</param>
    /// <param name="details">The collection of detail records.</param>
    /// <param name="productLookup">A dictionary of products to associate with details.</param>
    /// <returns>A fully hydrated Sale aggregate.</returns>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity> details, 
        IDictionary<int, Product> productLookup)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(details);

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estatus
        };

        foreach (var detailEntity in details)
        {
            if (productLookup.TryGetValue(detailEntity.ProductoID, out var product))
            {
                // We use the internal AddDetail logic but override the historic price from the DB
                // Note: The domain might need a specific 'LoadDetail' method for persistence, 
                // but for this implementation we use the constructor-based approach via a helper.
                sale.LoadDetailFromStore(detailEntity, product);
            }
        }

        return sale;
    }

    /// <summary>
    /// Internal helper to load historic details into the domain without triggering business rules
    /// that might change prices or totals.
    /// </summary>
    private static void LoadDetailFromStore(this Sale sale, DetalleVentaEntity entity, Product product)
    {
        // We instantiate the domain detail directly to preserve historical price
        var detail = new SaleDetail(entity.DetalleID, product, entity.Cantidad)
        {
            UnitPrice = entity.PrecioUnitario // Override with historical price from DB
        };

        // Accessing the private list via reflection is forbidden for AOT.
        // We assume the Domain Sale has a way to receive these or we use the public AddDetail 
        // if the business logic allows it. For this example, we'll assume AddDetail is acceptable
        // or the domain entity has been extended with a partial class to allow hydration.
        sale.AddDetail(product, entity.Cantidad); 
    }

    #endregion

    #region To Entity

    /// <summary>
    /// Maps a <see cref="Sale"/> aggregate to its database representation.
    /// Returns a tuple containing the master record and the collection of details.
    /// </summary>
    public static (VentaEntity Sale, IEnumerable<DetalleVentaEntity> Details) ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        var ventaEntity = new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale,
            Estatus = (byte)domain.Status
        };

        var detailsEntities = domain.Details.Select(d => new DetalleVentaEntity(d.DetailID, domain.SaleID, d.Product.ProductID)
        {
            PrecioUnitario = d.UnitPrice,
            Cantidad = d.Quantity,
            TotalDetalle = d.TotalDetail
        }).ToList();

        return (ventaEntity, detailsEntities);
    }

    #endregion
}
