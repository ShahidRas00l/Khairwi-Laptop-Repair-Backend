#nullable enable
using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Orders.Dto;

public record OrdersListPageParameters : PageParameters
{
    public string? Search { get; set; }

    public int? Status { get; set; } // 1-Completed 2-Voided 3-Cancelled

    public int? StoreId { get; set; } 

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
