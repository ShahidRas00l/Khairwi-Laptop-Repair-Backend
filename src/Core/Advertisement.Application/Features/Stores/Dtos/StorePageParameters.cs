using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Stores.Dtos;

public record StorePageParameters : PageParameters
{
    public string? Search { get; set; }
    public int? Status { get; set; }
}
