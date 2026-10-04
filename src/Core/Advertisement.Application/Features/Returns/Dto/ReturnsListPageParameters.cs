using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Returns.Dto;

public record ReturnsListPageParameters : PageParameters
{
    public string? Search { get; set; }

    public int? StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
