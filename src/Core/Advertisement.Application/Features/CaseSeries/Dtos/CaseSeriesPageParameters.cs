using Advertisement.Application.Common;

namespace Advertisement.Application.Features.CaseSeries.Dtos;

public record CaseSeriesPageParameters : PageParameters
{
    public string? Search { get; set; }

    public int? StoreId { get; set; }
}
