using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record UpdateStoreCommand(UpdateStoreDto Store) : IRequest<OperationResult<bool>>;
