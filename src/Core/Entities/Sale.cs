using System.Collections.ObjectModel;

namespace UTMMartek_Lalo.Core.Entities;

/// <summary>
/// Pure Domain Entity representing a Sale (Aggregate Root).
/// Manages business logic for sales transactions.
/// </summary>
public class Sale(int saleID, string folio)
{
    public int SaleID { get; } = saleID;
    public string Folio { get; } = folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    private readonly List<SaleDetail> _details = [];
    public IReadOnlyCollection<SaleDetail> Details => _details.AsReadOnly();

    /// <summary>
    /// Calculated aggregate property for total items.
    /// </summary>
    public int TotalItems => _details.Sum(d => d.Quantity);

    /// <summary>
    /// Calculated aggregate property for total sale value.
    /// </summary>
    public decimal TotalSale => _details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Domain method to add details to the sale.
    /// </summary>
    public void AddDetail(Product product, int quantity)
    {
        if (Status != SaleStatus.Pending)
            throw new InvalidOperationException("Cannot add details to a sale that is not pending.");

        var detailID = _details.Count + 1; // Simplistic ID generation for domain logic demo
        _details.Add(new SaleDetail(detailID, product, quantity));
    }
}
