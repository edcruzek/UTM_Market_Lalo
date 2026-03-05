namespace UTMMartek_Lalo.Core.Entities;

/// <summary>
/// Pure Domain Entity representing a Product.
/// Optimized for .NET 10 and C# 14.
/// </summary>
public class Product(int productID, string sku)
{
    public int ProductID { get; } = productID;
    public string SKU { get; } = sku;

    public required string Name { get; set; }
    public string? Brand { get; set; }

    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(Stock), "Stock cannot be negative.");
            field = value;
        }
    }
}
