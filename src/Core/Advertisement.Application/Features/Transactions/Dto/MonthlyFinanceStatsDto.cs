namespace Advertisement.Application.Features.Transactions.Dto;

public record MonthlyFinanceStatsDto
{
    public FinanceStat Income { get; set; }
    public FinanceStat Expense { get; set; }
    public FinanceStat NetProfit { get; set; }
    public FinanceStat ProfitMargin { get; set; }
}

public record FinanceStat
{
    public decimal Value { get; set; }
    public decimal PercentageChange { get; set; }
    public bool IsIncrease { get; set; }
}