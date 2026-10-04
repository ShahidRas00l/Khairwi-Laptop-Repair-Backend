using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.Stats;

public class MonthlyFinanceStatsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<MonthlyFinanceStatsQuery, OperationResult<MonthlyFinanceStatsDto>>
{
    public async ValueTask<OperationResult<MonthlyFinanceStatsDto>> Handle(MonthlyFinanceStatsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var currentMonthStart = new DateTime(now.Year, now.Month, 1);
        var previousMonthStart = currentMonthStart.AddMonths(-1);
        var previousMonthEnd = currentMonthStart.AddDays(-1);

        var transactions = await unitOfWork.TransactionRepository.GetByDateFromAsync(previousMonthStart, identityService.GetStoreId().Value);

        var currentMonth = transactions.Where(t => t.Date >= currentMonthStart && t.Date < currentMonthStart.AddMonths(1));
        var previousMonth = transactions.Where(t => t.Date >= previousMonthStart && t.Date < currentMonthStart);

        decimal currIncome = currentMonth.Where(t => t.Status == 1).Sum(t => t.Amount);
        decimal prevIncome = previousMonth.Where(t => t.Status == 1).Sum(t => t.Amount);

        decimal currExpense = currentMonth.Where(t => t.Status == 2).Sum(t => t.Amount);
        decimal prevExpense = previousMonth.Where(t => t.Status == 2).Sum(t => t.Amount);

        decimal currProfit = currIncome - currExpense;
        decimal prevProfit = prevIncome - prevExpense;

        decimal currMargin = currIncome == 0 ? 0 : (currProfit / currIncome) * 100;
        decimal prevMargin = prevIncome == 0 ? 0 : (prevProfit / prevIncome) * 100;

        MonthlyFinanceStatsDto dto = new()
        {
            Income = GetStat(currIncome, prevIncome),
            Expense = GetStat(currExpense, prevExpense),
            NetProfit = GetStat(currProfit, prevProfit),
            ProfitMargin = GetStat(currMargin, prevMargin)
        };

        return OperationResult<MonthlyFinanceStatsDto>.SuccessResult(dto);
    }

    private static FinanceStat GetStat(decimal current, decimal previous)
    {
        decimal diff = current - previous;
        bool isIncrease = diff >= 0;
        decimal percent;

        if (previous == 0)
        {
            if (current == 0)
            {
                percent = 0;
            }
            else
            {
                percent = 100;
            }
        }
        else
        {
            percent = Math.Abs(diff) / Math.Abs(previous) * 100;
        }

        return new FinanceStat
        {
            Value = current,
            PercentageChange = Math.Round(percent, 1),
            IsIncrease = isIncrease
        };
    }
}