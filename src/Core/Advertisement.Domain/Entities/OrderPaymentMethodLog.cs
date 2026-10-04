using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class OrderPaymentMethodLog : BaseEntity<int>
{
    public int OrderId { get; set; }
    public string PreviousPaymentMethod { get; set; } = default!;
    public string NewPaymentMethod { get; set; } = default!;
    public decimal PreviousCardAmount { get; set; }
    public decimal PreviousCashAmount { get; set; }
    public decimal PreviousTenderedAmount { get; set; }
    public decimal NewCardAmount { get; set; }
    public decimal NewCashAmount { get; set; }
    public decimal NewTenderedAmount { get; set; }
    public int ChangedBy { get; set; }
    public string Reason { get; set; } = default!;
    public DateTime ChangedAt { get; set; }

    public Order Order { get; set; } = default!;
    public User.User ChangedByUser { get; set; } = default!;
}