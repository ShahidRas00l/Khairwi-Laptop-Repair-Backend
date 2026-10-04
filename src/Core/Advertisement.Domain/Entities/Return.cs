#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Return : BaseEntity<int>
{
    public int OrderId { get; set; }
    public virtual Order Order { get; set; } = default!;
    public int ReturnedById { get; set; } // User or customer who returned
    public virtual User.User ReturnedBy { get; set; } = default!;
    public string? Notes { get; set; }
    public virtual List<ReturnItem> Items { get; set; } = [];
    public decimal TotalRefundAmount { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }
    public bool FullReturned { get; set; }
}
