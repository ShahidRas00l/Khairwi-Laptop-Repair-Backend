using Advertisement.Application.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.BookRepairs.Dtos;

public record BookRepairPageParameters : PageParameters
{
    public string? Search { get; set; }
    public BookRepairStatus? Status { get; set; }
    public int? StoreId { get; set; }
}
