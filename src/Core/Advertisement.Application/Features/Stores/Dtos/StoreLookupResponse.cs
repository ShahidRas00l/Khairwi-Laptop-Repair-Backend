namespace Advertisement.Application.Features.Stores.Dtos;

public record StoreLookupResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
