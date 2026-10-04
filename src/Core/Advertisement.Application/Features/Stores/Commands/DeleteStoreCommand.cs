using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record DeleteStoreCommand(int Id) : IRequest<OperationResult<bool>>;
