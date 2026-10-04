namespace Advertisement.Application.Features.Returns.Dto;

public record ReturnsListResponse
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalRefundAmount { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }
    public string ReturnedByName { get; set; } = string.Empty;
    public DateTime CreatedTime { get; set; }
}
