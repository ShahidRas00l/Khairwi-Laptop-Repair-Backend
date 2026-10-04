using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Commands;

public record DeleteCustomerCommand(int Id) : IRequest<OperationResult<bool>>;
