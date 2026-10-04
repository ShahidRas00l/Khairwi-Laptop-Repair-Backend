using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Transfer;

public record TransferWalkInPurchaseCommand(TransferWalkInPurchaseDto Dto) : IRequest<OperationResult<bool>>;
