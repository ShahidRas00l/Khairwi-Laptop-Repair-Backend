using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public enum StockAdjustmentType
{
    Increase = 1,
    Decrease = 2
}

public class StockAdjustment : BaseEntity<int>
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int? ProductStockId { get; set; } // Reference to specific product stock batch
    public ProductStock? ProductStock { get; set; }
    public DateTime? TargetPurchaseDate { get; set; } // For targeting specific batch by purchase date
    public int Quantity { get; set; }
    public int PreviousQuantity { get; set; }
    public int NewQuantity { get; set; }
    public StockAdjustmentType Type { get; set; }
    public string? Reason { get; set; } // Reason for adjustment
    public int AdjustedById { get; set; }
    public User.User AdjustedBy { get; set; } = default!;
    public DateTime AdjustmentDateTime { get; set; }
}
