using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Delete;

public record DeletePurchaseCommand(int Id) : IRequest<OperationResult<bool>>;
