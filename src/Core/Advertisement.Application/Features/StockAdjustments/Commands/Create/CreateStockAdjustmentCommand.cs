using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StockAdjustments.Commands.Create;

public record CreateStockAdjustmentCommand : IRequest<OperationResult<bool>>
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int Type { get; set; } // 1 = Increase, 2 = Decrease
    public DateTime? TargetPurchaseDate { get; set; } // Target specific batch by purchase date
    public string? Reason { get; set; }
}
