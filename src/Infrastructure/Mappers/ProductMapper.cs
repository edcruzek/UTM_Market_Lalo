using UTMMartek_Lalo.Core.Entities;
using UTMMartek_Lalo.Infrastructure.Models.Data;

namespace UTMMartek_Lalo.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático de alto rendimiento para la entidad Producto.
/// Diseñado para .NET 10 Native AOT con cero uso de reflexión.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte una entidad de persistencia (ProductoEntity) al modelo de dominio (Product).
    /// </summary>
    /// <param name="entity">Entidad de base de datos proveniente de Infrastructure.</param>
    /// <returns>Objeto de negocio puro para la capa Core.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Traducción explícita de propiedades para evitar reflexión
        return new Product(entity.ProductoID, entity.SKU)
        {
            Name = entity.Nombre,
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Convierte un objeto de dominio (Product) a la entidad de persistencia (ProductoEntity).
    /// </summary>
    /// <param name="domain">Objeto de negocio de la capa Core.</param>
    /// <returns>Entidad de datos para la capa Infrastructure.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Traducción inversa: Domain Name -> Data Nombre, etc.
        return new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }

    /// <summary>
    /// Actualiza una instancia de dominio existente desde una entidad de datos.
    /// Utiliza patrones de seguridad de nulidad de .NET 10.
    /// </summary>
    public static void UpdateFrom(this Product domain, ProductoEntity? entity)
    {
        if (entity is null) return;

        domain.Name = entity.Nombre;
        domain.Brand = entity.Marca;
        domain.Price = entity.Precio;
        domain.Stock = entity.Stock;
    }
}
