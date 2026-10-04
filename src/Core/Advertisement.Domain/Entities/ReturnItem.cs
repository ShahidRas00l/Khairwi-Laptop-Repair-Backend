using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class ReturnItem : BaseEntity<int>
{
    public int ReturnId { get; set; }
    public virtual Return Return { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal RefundAmount { get; set; }
    public string? Reason { get; set; }

    public bool FullReturned { get; set; }

    public int ProductId { get; set; }
}
