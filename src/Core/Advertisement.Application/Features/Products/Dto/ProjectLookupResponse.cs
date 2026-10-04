namespace Advertisement.Application.Features.Products.Dto;

public record ProjectLookupResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}
