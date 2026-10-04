#nullable enable
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.Transactions.Dto;

public record TransactionResponse
{
    public int Id { get; set; }
    public string Description { get; set; } = default!;
    public string? ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int Status { get; set; } // 1-Paid, 2-Pending 
    public TransactionType Type { get; set; }
    public int? SupplierId { get; set; }
    public string SupplierName { get; set; } = default!;
}

public record TransactionDetailsResponse : TransactionResponse
{
    public List<ProductStockItemResponse> ProductStocks { get; set; } = new();
}
