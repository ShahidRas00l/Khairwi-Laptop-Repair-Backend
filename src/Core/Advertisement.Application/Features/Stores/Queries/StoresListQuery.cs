using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public record StoresListQuery(StorePageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<StoreResponse>>>;
