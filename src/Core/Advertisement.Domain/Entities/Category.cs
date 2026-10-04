namespace Advertisement.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int? StoreId { get; set; }
    public MainCategory MainCategory { get; set; }
    public bool IsDefault { get; set; }
    public int SortNumber { get; set; }
    public ICollection<Product> Products { get; set; }
}

/// <summary>
/// Main category classification for products
/// Values 1-3: Serialized items (individually tracked with unique identifiers)
/// Values 4-6: Non-serialized bulk items (managed in bulk quantities with batch tracking)
/// </summary>
public enum MainCategory
{
    // Serialized Items (Individual tracking, Stock=1 per unit, Device logging enabled)
    Mobile = 1,
    Laptop = 2,
    Tablet = 3,

    // Non-serialized Items (Bulk tracking, FIFO stock management, No device logging)
    Accessories = 4,
    Case = 5,
    Others = 6,
    LabRepair = 7,
    ShopRepair = 8,
    DeviceSale = 9,
}

