#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Supplier : BaseEntity<int>
{
    public string Name { get; set; } = default!;

    public string Notes { get; set; } = default!;

    public string ContactPersonName { get; set; } = default!;

    public string ContactPersonEmail { get; set; } = default!;

    public string ContactPersonMobile { get; set; } = default!;

    public int Status { get; set; } // 1 = Distributor, 2 = Wholesaler 3 = Manufacturer 4 = Retailer

    public int SortNumber { get; set; } // Display order (1, 2, 3, etc.)

    public ICollection<Product> Products { get; set; } = default!;

    public ICollection<Transaction> Transactions { get; set; } = default!;
}
