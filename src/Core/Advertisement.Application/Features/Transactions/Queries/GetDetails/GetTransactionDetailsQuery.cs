using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.GetDetails;

public record GetTransactionDetailsQuery(int Id) : IRequest<OperationResult<TransactionDetailsResponse>>;
