using System.ComponentModel.DataAnnotations;

namespace UTMMartek_Lalo.Infrastructure.Persistence;

/// <summary>
/// Configuration options for the database.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string DefaultConnection 
    { 
        get; 
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("The DefaultConnection cannot be null or empty.") 
            : value; 
    } = string.Empty;
}
