#nullable enable
using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Purchases.Dto;

public record PurchasesPageParameters : PageParameters
{
    public string? Search { get; set; }

    public int? StoreId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
