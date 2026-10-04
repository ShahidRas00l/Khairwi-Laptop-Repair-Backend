#nullable enable
using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Activites.Dto;

public record ActivityListParameters : PageParameters
{
    public string? Search { get; set; } = default!;
}
