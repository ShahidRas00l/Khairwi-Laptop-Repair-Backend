#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class OrderItem : BaseEntity<int>
{
    public int InvoiceId { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; } = default!;
    public string? ModelNumber { get; set; } = default!;
    public string? Color { get; set; } = default!;
    public decimal PurchasedPrice { get; set; }
    public decimal SellPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal Discount { get; set; } = 0;
    public decimal TotalDiscount { get; set; } = 0;
    public int ProductId { get; set; }
    public virtual Order Invoice { get; set; } = default!;
}