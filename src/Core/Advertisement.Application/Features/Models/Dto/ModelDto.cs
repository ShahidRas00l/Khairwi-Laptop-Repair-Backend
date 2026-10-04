using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.Models.Dto;

public record ModelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Make Make { get; set; }
}

public record CreateModelDto
{
    public string Name { get; set; } = string.Empty;
    public Make Make { get; set; }
}

public record UpdateModelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Make Make { get; set; }
}
