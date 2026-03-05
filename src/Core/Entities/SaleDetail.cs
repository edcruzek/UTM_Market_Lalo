namespace UTMMartek_Lalo.Core.Entities;

/// <summary>
/// Pure Domain Entity representing the detail of a sale.
/// Encapsulates the historical price and quantity.
/// </summary>
public class SaleDetail(int detailID, Product product, int quantity)
{
    public int DetailID { get; } = detailID;
    public Product Product { get; } = product;
    
    // Captures the price at the moment of sale to preserve history
    public decimal UnitPrice { get; init; } = product.Price;

    public int Quantity
    {
        get => field;
        set
        {
            if (value <= 0) throw new ArgumentOutOfRangeException(nameof(Quantity), "Quantity must be greater than zero.");
            field = value;
        }
    } = quantity;

    /// <summary>
    /// Calculated property for the detail total.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
