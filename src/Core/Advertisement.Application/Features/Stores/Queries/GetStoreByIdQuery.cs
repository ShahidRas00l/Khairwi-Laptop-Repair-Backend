using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public record GetStoreByIdQuery(int Id) : IRequest<OperationResult<StoreResponse>>;
