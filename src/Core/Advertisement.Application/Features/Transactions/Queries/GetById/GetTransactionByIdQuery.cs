using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.GetById;

public record GetTransactionByIdQuery(int Id) : IRequest<OperationResult<TransactionResponse>>;