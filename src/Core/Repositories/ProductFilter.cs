namespace UTMMartek_Lalo.Core.Repositories;

/// <summary>
/// Criteria object for searching products without relying on generic expressions,
/// ensuring full compatibility with Native AOT in .NET 10.
/// </summary>
public sealed record ProductFilter
{
    public string? SKU { get; init; }
    public string? Name { get; init; }
    public string? Brand { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? OnlyWithStock { get; init; }
}
