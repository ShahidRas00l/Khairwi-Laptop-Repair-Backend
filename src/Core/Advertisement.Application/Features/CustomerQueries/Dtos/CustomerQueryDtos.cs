using Advertisement.Application.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerQueries.Dtos;

public record CreateCustomerQueryDto(string Subject, string Message);

public record CustomerQueryResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public CustomerQueryStatus Status { get; set; }
    public string? AdminReply { get; set; }
    public DateTime? RepliedTime { get; set; }
    public DateTime CreatedTime { get; set; }
}

public record CustomerQueryPageParameters : PageParameters
{
    public int? StoreId { get; set; }
    public int? CustomerId { get; set; }
    public CustomerQueryStatus? Status { get; set; }
    public string? Search { get; set; }
}
