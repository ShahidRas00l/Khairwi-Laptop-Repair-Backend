namespace Advertisement.Application.Features.Terminals.Dtos;

public record AssignedTerminalResponse
{
    public int Id { get; set; }
    public string DojoTerminalId { get; set; } = string.Empty;
    public string Tid { get; set; } = string.Empty;
    public string? Status { get; set; }
    public DateTime CreatedTime { get; set; }
}
