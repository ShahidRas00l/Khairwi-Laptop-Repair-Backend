#nullable enable
using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class Transaction : BaseEntity<int>
{
    public string Description { get; set; } = default!;
    public string? ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int Status { get; set; } // 1-Paid, 2-Pending 
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public int? TransactionCategoryId { get; set; }
    public virtual TransactionCategory TransactionCategory { get; set; } = default!;
    public int? SupplierId { get; set; }
    public virtual Supplier? Supplier { get; set; }
}