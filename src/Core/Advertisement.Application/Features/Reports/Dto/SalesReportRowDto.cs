using System;

namespace Advertisement.Application.Features.Reports.Dto;

public class SalesReportRowDto
{
    public DateTime Date { get; set; }
    public string DayName { get; set; } = string.Empty;
    public decimal ActualTotalSales { get; set; }
    public decimal TotalSales { get; set; }
    public decimal CashSales { get; set; }
    public decimal CardSales { get; set; }
    public decimal PaidOut { get; set; }
    public decimal RefundOut { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Expense { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
}
