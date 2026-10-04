using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.Delete;

public record DeleteProductCommand(int Id) : IRequest<OperationResult<bool>>;