using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Commands;

public record CreateCustomerCommand(CreateCustomerDto Dto) : IRequest<OperationResult<bool>>;
