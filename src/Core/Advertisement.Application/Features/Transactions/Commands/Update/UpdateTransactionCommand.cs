using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Commands.Update;

public record UpdateTransactionCommand(
    int Id, 
    string Description,
    string ReferenceNumber,
    decimal Amount,
    DateTime Date,
    int Status,
    int SupplierId
) : IRequest<OperationResult<bool>>;