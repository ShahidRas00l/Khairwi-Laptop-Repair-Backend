#nullable enable
using Advertisement.Application.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.Transactions.Dto;

public record TransactionPageParameters : PageParameters
{
    public string? Search { get; set; }
    public int? SupplierId { get; set; } 
    public int? Status { get; set; } // 1-Paid, 2-Pending
    public TransactionType? Type { get; set; } // 1-Expense, 2-Refund 3-Archive
    public int? StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
