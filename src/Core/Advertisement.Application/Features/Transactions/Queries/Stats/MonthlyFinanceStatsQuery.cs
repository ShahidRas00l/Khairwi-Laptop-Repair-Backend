using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.Stats;

public record MonthlyFinanceStatsQuery() : IRequest<OperationResult<MonthlyFinanceStatsDto>>;