using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.ChangePaymentMethod;

public record ChangeOrderPaymentMethodCommand(ChangePaymentMethodDto Request) : IRequest<OperationResult<bool>>;