#nullable enable
using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Purchases.Dtos;

public record WalkInPurchaseTransferLogPageParameters : PageParameters
{
    public int? WalkInPurchaseId { get; set; }
    public int? FromStoreId { get; set; }
    public int? ToStoreId { get; set; }
    public int? StoreId { get; set; }
}
