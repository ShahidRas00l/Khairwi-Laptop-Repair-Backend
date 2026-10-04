namespace Advertisement.Application.Features.Orders.Dto;

public record OrderPaymentMethodLogResponse
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = default!;
    public string PreviousPaymentMethod { get; set; } = default!;
    public string NewPaymentMethod { get; set; } = default!;
    public decimal PreviousCardAmount { get; set; }
    public decimal PreviousCashAmount { get; set; }
    public decimal PreviousTenderedAmount { get; set; }
    public decimal NewCardAmount { get; set; }
    public decimal NewCashAmount { get; set; }
    public decimal NewTenderedAmount { get; set; }
    public int ChangedBy { get; set; }
    public string ChangedByName { get; set; } = default!;
    public string Reason { get; set; } = default!;
    public DateTime ChangedAt { get; set; }
}