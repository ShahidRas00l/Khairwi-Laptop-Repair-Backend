namespace Advertisement.Application.Features.Reports.Dto;

public class DashboardReportDto
{
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int VoidOrders { get; set; }
    public int TotalCashOrdersCount { get; set; }
    public int TotalCardOrdersCount { get; set; }
    public int HybridOrdersCount { get; set; }
    public decimal ActualTotalSales { get; set; }
    public decimal TotalSales { get; set; }
    public decimal CashSales { get; set; }
    public decimal CardSales { get; set; }
    public decimal TotalPaidOut { get; set; }
    public decimal TotalRefundOut { get; set; }
    public decimal CashRefundAmount { get; set; }
    public decimal CardRefundAmount { get; set; }

    public List<ColorDto> Colors { get; set; } =
[
    new ColorDto { Name = "Clear", Id = "Clear" },
    new ColorDto { Name = "Black", Id = "Black" },
    new ColorDto { Name = "Smoke", Id = "Smoke" },
    new ColorDto { Name = "Blue", Id = "Blue" },
    new ColorDto { Name = "Red", Id = "Red" },
    new ColorDto { Name = "Rose gold", Id = "Rose gold" },
    new ColorDto { Name = "Green", Id = "Green" },
    new ColorDto { Name = "Silver", Id = "Silver" },
    new ColorDto { Name = "Pink", Id = "Pink" },
    new ColorDto { Name = "Brown", Id = "Brown" },
    new ColorDto { Name = "Purple", Id = "Purple" },
    new ColorDto { Name = "Cream", Id = "Cream" },
    new ColorDto { Name = "Light Pink", Id = "Light Pink" },
    new ColorDto { Name = "Orange", Id = "Orange" },
    new ColorDto { Name = "White", Id = "White" },
    new ColorDto { Name = "Gray", Id = "Gray" },
    new ColorDto { Name = "Gold", Id = "Gold" },
    new ColorDto { Name = "Deep Purple", Id = "Deep Purple" },
    new ColorDto { Name = "Navy", Id = "Navy" },
    new ColorDto { Name = "Yellow", Id = "Yellow" },
    new ColorDto { Name = "Transperent", Id = "Transperent" }
];
}

public class ColorDto
{
    public string Name { get; set; }
    public string Id { get; set; }
}