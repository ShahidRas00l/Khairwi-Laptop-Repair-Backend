#nullable enable
namespace Advertisement.Application.Features.Orders.Dto;

public record OrderListResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = default!;
    public decimal SubTotal { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal CardAmount { get; set; }
    public decimal CashAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal DiscountAmount { get; set; }
    public int Status { get; set; } // 1-Completed 2-Void 3-Cancelled
    public string? Notes { get; set; }
    public string PaymentMethod { get; set; } = default!;
    public int PlacedById { get; set; }
    public string PlacedByName { get; set; } = default!;
    public int Items { get; set; }
    public DateTime CreatedTime { get; set; }
}

