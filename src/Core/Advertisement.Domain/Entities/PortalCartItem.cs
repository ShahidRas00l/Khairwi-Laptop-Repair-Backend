using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class PortalCartItem : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int Quantity { get; set; }
}
