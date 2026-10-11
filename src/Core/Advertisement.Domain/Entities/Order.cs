#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Order : BaseEntity<int>
{
    public string Number { get; set; } = default!;
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal CardAmount { get; set; }
    public decimal CashAmount { get; set; }
    public decimal ChangeDueAmount { get; set; }
    public decimal TenderedAmount { get; set; }
    public int Status { get; set; } // 1-Completed 2-Void 3-Cancelled 4-Pending
    public string? Notes { get; set; }
    public string PaymentMethod { get; set; } = default!;
    public string? PaymentIntentId { get; set; }
    public string? PaymentIntentStatus { get; set; }
    public int PlacedById { get; set; }
    public User.User PlacedBy { get; set; } = default!;
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public virtual List<OrderItem> Items { get; set; } = [];
    public virtual List<OrderPaymentMethodLog> PaymentMethodLogs { get; set; } = [];
}