namespace Advertisement.Application.Features.Reports.Dto;

public class SingleDaySalesReportDto
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreAddress { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int TotalCashOrdersCount { get; set; }
    public int TotalCardOrdersCount { get; set; }
    public int HybridOrdersCount { get; set; }
    public decimal ActualTotalSales { get; set; }
    public decimal TotalSales { get; set; }
    public decimal CashSales { get; set; }
    public decimal CardSales { get; set; }
    public decimal PaidOut { get; set; }
    public decimal TotalRefundOut { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }
    public decimal TotalExpenseAmount { get; set; }
    public List<SingleDaySalesItemDto> Items { get; set; } = [];
    public List<SingleDaySalesItemDto> ReturnedItems { get; set; } = [];
    public List<SingleDayPaidOutItemDto> PaidOutItems { get; set; } = [];
}

public class SingleDaySalesItemDto
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalDiscount { get; set; }  
    public bool FullReturned { get; set; }
}

public class SingleDayPaidOutItemDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
