using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.Categories.Dto;

public record CategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Items { get; set; }
    public MainCategory MainCategory { get; set; }
    public bool IsDefault { get; set; }
    public int SortNumber { get; set; }
}
