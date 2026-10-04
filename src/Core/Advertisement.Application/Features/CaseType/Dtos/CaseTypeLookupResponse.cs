namespace Advertisement.Application.Features.CaseType.Dtos;

public record CaseTypeLookupResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
