using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Queries;

public record BookRepairsListQuery(BookRepairPageParameters PageParameters)
    : IRequest<OperationResult<PaginatedResponse<BookRepairResponse>>>;
