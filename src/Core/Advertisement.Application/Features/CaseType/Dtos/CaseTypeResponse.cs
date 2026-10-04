using Advertisement.Application.Features.CaseType.Dtos;

namespace Advertisement.Application.Features.CaseType.Dtos;

public record CaseTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public int Items { get; set; }
}
