namespace UTMMartek_Lalo.Infrastructure.Models.Data;

public record CustomerEntity(
    int CustomerId,
    string FullName,
    string Email,
    bool IsActive
);
