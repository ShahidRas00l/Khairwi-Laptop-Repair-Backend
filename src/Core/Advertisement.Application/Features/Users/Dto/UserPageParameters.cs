using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Users.Dto;

public record UserPageParameters : PageParameters
{
    public int? Status { get; set; }

    public string? Search { get; set; }

    public int? StoreId { get; set; }
}
