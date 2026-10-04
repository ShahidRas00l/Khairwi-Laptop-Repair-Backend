using Advertisement.Application.Common;

namespace Advertisement.Application.Features.StockAdjustments.Dto;

public record StockAdjustmentPageParameters : PageParameters
{
    public int? StoreId { get; set; }
    public int? ProductId { get; set; }
    public string? Search { get; set; } = default!;
}
