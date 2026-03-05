namespace UTMMartek_Lalo.Infrastructure.Models.Data;

/// <summary>
/// Data Entity for the 'Producto' table.
/// Mapped 1:1 for high-performance manual mapping and Native AOT.
/// </summary>
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; } = productoID;
    public string SKU { get; } = sku;

    public required string Nombre { get; set; }
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(Precio), "Precio must be >= 0 (CK_Producto_Precio).");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(Stock), "Stock must be >= 0 (CK_Producto_Stock).");
            field = value;
        }
    }
}
