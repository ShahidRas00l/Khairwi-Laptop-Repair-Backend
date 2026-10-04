using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.ProductStocks.Dto;

public record ProductVariantStockDto
{
    public int VariantId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public Make Make { get; set; }
    public int TotalStock { get; set; }
}
