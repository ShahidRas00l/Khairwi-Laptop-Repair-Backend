namespace Advertisement.Application.Features.Orders.Dto;

public record ChangePaymentMethodDto
{
    public int OrderId { get; set; }
    public string NewPaymentMethod { get; set; } = default!; // "Cash" or "Card"
    public string Reason { get; set; } = default!;
    public decimal? TenderedAmount { get; set; } // For cash payments - optional, defaults to GrandTotal if not provided
}