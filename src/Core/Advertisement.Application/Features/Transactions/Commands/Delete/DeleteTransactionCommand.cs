using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Commands.Delete;

public record DeleteTransactionCommand(int Id) : IRequest<OperationResult<bool>>;