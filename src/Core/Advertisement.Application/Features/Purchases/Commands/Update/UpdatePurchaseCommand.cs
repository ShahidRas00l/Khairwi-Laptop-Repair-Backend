using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Update;

public record UpdatePurchaseCommand(UpdatePurchaseDto UpdatePurchaseDto) : IRequest<OperationResult<bool>>;
