namespace Advertisement.Application.Features.Brands.Dto;

public record BrandResponse
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Items { get; set; }
}
