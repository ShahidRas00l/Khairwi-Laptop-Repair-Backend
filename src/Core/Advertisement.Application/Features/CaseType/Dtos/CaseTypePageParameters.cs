using Advertisement.Application.Common;

namespace Advertisement.Application.Features.CaseType.Dtos;

public record CaseTypePageParameters : PageParameters
{
    public string? Search { get; set; }

    public int? StoreId { get; set; }
}
