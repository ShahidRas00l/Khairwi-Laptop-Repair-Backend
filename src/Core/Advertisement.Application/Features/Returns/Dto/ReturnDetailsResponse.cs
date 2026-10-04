namespace Advertisement.Application.Features.Returns.Dto;

public record ReturnItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal RefundAmount { get; set; }
    public string? Reason { get; set; }
}

public record ReturnDetailsResponse
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalRefundAmount { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }
    public string ReturnedByName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<ReturnItemDto> Items { get; set; } = new();
    public DateTime CreatedTime { get; set; }
    public bool FullReturned { get; set; }
}
