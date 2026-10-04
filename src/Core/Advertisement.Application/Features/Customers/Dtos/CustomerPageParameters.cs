using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Customers.Dtos;

public record CustomerPageParameters : PageParameters
{
    public string? Search { get; set; }
    public int? StoreId { get; set; }
}
