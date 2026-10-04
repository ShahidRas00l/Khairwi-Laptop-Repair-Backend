namespace Advertisement.Application.Features.StockAdjustments.Dto;

public record StockAdjustmentResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Color { get; set; }
    public string ModelNumber { get; set; }
    public int Quantity { get; set; }
    public int PreviousQuantity { get; set; }
    public int NewQuantity { get; set; }
    public string Type { get; set; } = string.Empty;
    public int AdjustedById { get; set; }
    public string AdjustedByName { get; set; } = string.Empty;
    public DateTime AdjustmentDateTime { get; set; }
}
