namespace Advertisement.Application.Features.Colors.Dto;

public record ColorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public record CreateColorDto
{
    public string Name { get; set; } = string.Empty;
}

public record UpdateColorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
