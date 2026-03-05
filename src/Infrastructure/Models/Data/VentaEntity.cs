namespace UTMMartek_Lalo.Infrastructure.Models.Data;

/// <summary>
/// Data Entity for the 'Venta' table.
/// Mapped 1:1 for high-performance manual mapping and Native AOT.
/// </summary>
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; } = ventaID;
    public string Folio { get; } = folio;

    public DateTime FechaVenta { get; set; }

    public int TotalArticulos
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(TotalArticulos), "TotalArticulos must be >= 0 (CK_Venta_TotalArticulos).");
            field = value;
        }
    }

    public decimal TotalVenta
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(TotalVenta), "TotalVenta must be >= 0 (CK_Venta_TotalVenta).");
            field = value;
        }
    }

    public byte Estatus
    {
        get => field;
        set
        {
            if (value is < 1 or > 3) throw new ArgumentOutOfRangeException(nameof(Estatus), "Estatus must be 1, 2, or 3 (CK_Venta_Estatus).");
            field = value;
        }
    }
}
