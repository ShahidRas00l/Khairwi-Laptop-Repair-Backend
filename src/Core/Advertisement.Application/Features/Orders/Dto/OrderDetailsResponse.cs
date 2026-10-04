#nullable enable
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.Orders.Dto;

public record OrderDetailsResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = default!;
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal CardAmount { get; set; }
    public decimal CashAmount { get; set; }
    public decimal ChangeDueAmount { get; set; }
    public int Status { get; set; } // 1-Completed 2-Void 3-Cancelled
    public string? Notes { get; set; }
    public string PaymentMethod { get; set; } = default!;
    public int PlacedById { get; set; }
    public string PlacedByName { get; set; } = default!;
    public decimal Refunded { get; set; }
    public DateTime CreationTime { get; set; }
    public decimal TenderedAmount { get; set; }
    public List<OrderItemDto> Items { get; set; } = default!;

}

public record OrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal PurchasedPrice { get; set; }
    public decimal SellPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalDiscount { get; set; }
    public MainCategory MainCategory { get; set; }
    public string? ModelNumber { get; set; } = default!;
    public string? Color { get; set; } = default!;
    public string? Imei1 { get; set; }
    public string? Imei2 { get; set; }
    public string? Ram { get; set; }
    public string? StorageCapacity { get; set; }
}