namespace UTMMartek_Lalo.Infrastructure.Models.Data;

/// <summary>
/// Data Entity for the 'DetalleVenta' table.
/// Mapped 1:1 for high-performance manual mapping and Native AOT.
/// </summary>
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; } = detalleID;
    public int VentaID { get; } = ventaID;
    public int ProductoID { get; } = productoID;

    public decimal PrecioUnitario
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(PrecioUnitario), "PrecioUnitario must be >= 0 (CK_DetalleVenta_PrecioUnitario).");
            field = value;
        }
    }

    public int Cantidad
    {
        get => field;
        set
        {
            if (value <= 0) throw new ArgumentOutOfRangeException(nameof(Cantidad), "Cantidad must be > 0 (CK_DetalleVenta_Cantidad).");
            field = value;
        }
    }

    public decimal TotalDetalle
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(TotalDetalle), "TotalDetalle must be >= 0 (CK_DetalleVenta_TotalDetalle).");
            field = value;
        }
    }
}
