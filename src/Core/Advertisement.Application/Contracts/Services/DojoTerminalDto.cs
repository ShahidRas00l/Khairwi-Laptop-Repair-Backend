namespace Advertisement.Application.Contracts.Services;

public record DojoTerminalDto
{
    public string Id { get; set; } = string.Empty;
    public DojoTerminalPropertiesDto Properties { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}

public record DojoTerminalPropertiesDto
{
    public string Tid { get; set; } = string.Empty;
}
