#nullable enable

using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Suppliers.Dtos;

public record SupplierPageParameters : PageParameters
{
    public int? Status { get; set; }

    public string? Search { get; set; }
}