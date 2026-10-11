using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Customer : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Store Store { get; set; } = default!;

    // Portal (end-user) login account linked to this customer record
    public int? UserId { get; set; }

    // Factory method for creating a new customer
    public static Customer Create(string name, string phoneNumber, string email, int storeId)
    {
        return new Customer
        {
            Name = name,
            PhoneNumber = phoneNumber,
            Email = email,
            StoreId = storeId
        };
    }

    // Domain method for updating customer details
    public void Update(string name, string phoneNumber, string email)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
    }
}
