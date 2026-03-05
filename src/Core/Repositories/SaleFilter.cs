namespace UTMMartek_Lalo.Core.Repositories;

using UTMMartek_Lalo.Core.Entities;

/// <summary>
/// Immutable record for filtering sales transactions, optimized for Native AOT.
/// Utilizes C# 14 primary constructors and the 'field' keyword for efficient property validation.
/// </summary>
public sealed record SaleFilter(DateTime? StartDate = null, SaleStatus? Status = null)
{
    /// <summary>
    /// Gets the end date for the filter. Includes validation to ensure it's not before the start date.
    /// </summary>
    public DateTime? EndDate
    {
        get => field;
        init
        {
            if (value.HasValue && StartDate.HasValue && value.Value < StartDate.Value)
            {
                throw new ArgumentOutOfRangeException(nameof(EndDate), "End date cannot be earlier than the start date.");
            }
            field = value;
        }
    } = null;

    /// <summary>
    /// Optional Folio filter for specific search.
    /// </summary>
    public string? Folio { get; init; }
}
