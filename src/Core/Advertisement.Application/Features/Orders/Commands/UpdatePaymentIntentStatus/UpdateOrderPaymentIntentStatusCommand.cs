using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.UpdatePaymentIntentStatus;

public record UpdateOrderPaymentIntentStatusCommand(string PaymentIntentId) : IRequest<OperationResult<bool>>;
