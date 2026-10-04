namespace Advertisement.Application.Features.ProductVariants.Dto;

public record ProductVariantDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int ModelId { get; set; }
    public int ColorId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
}
