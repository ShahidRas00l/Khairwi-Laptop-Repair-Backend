using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class PaidOut : BaseEntity<int>
{
    public string Description { get; set; }

    public decimal Amount { get; set; }

    public int? PurchaseId { get; set; }
    public WalkInPurchase? Purchase { get; set; }
}
