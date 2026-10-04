using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Orders.Dto;

public record OrderPaymentMethodLogPageParameters : PageParameters
{
    public int? StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public string? Search { get; set; } = string.Empty;
}