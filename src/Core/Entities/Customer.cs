namespace UTMMartek_Lalo.Core.Entities;

public class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    
    public string Email 
    { 
        get => field; 
        set 
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                throw new ArgumentException("Invalid email format.", nameof(Email));
            field = value;
        }
    } = string.Empty;

    public bool IsActive { get; set; } = true;
}
