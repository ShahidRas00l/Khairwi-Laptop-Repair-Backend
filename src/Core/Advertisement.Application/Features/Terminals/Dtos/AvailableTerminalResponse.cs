namespace Advertisement.Application.Features.Terminals.Dtos;

public record AvailableTerminalResponse
{
    public string Id { get; set; } = string.Empty;
    public string Tid { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
