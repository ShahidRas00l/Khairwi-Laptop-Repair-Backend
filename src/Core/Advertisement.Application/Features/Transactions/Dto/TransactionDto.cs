using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.Transactions.Dto;

public record TransactionDto
{
    public string Description { get; set; } = default!;
    public string ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int Status { get; set; } // 1-Paid, 2-Pending 3-Archive
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public int SupplierId { get; set; }
    public List<ProductStockDto> ProductStocks { get; set; } = [];
}
