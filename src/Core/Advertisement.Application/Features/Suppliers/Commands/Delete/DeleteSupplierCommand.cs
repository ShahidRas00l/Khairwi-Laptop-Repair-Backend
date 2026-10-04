using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Commands.Delete;

public record DeleteSupplierCommand(int ClientId) : IRequest<OperationResult<bool>>;