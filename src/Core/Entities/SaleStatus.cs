namespace UTMMartek_Lalo.Core.Entities;

/// <summary>
/// Defines the possible states of a Sale within the domain.
/// </summary>
public enum SaleStatus : byte
{
    Pending = 1,
    Completed = 2,
    Cancelled = 3
}
