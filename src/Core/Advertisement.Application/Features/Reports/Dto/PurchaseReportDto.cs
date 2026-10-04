namespace Advertisement.Application.Features.Reports.Dto;

public class PurchaseReportDto
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreAddress { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int TotalPurchasesCount { get; set; }
    public decimal TotalPurchasesAmount { get; set; }
    public int PendingPurchasesCount { get; set; }
    public decimal PendingPurchasesAmount { get; set; }
    public int BankTransferPurchasesCount { get; set; }
    public decimal BankTransferPurchasesAmount { get; set; }
    public int CompletedPurchasesCount { get; set; }
    public decimal CompletedPurchasesAmount { get; set; }
    public int PartiallyCompletedPurchasesCount { get; set; }
    public decimal PartiallyCompletedPurchasesAmount { get; set; }
}
