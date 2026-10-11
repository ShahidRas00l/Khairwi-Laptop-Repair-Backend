using Advertisement.Application.Common;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PortalRepairs;

public record CreatePortalRepairCommand(CreateBookRepairDto Dto) : IRequest<OperationResult<BookRepairResponse>>;

public record PortalRepairsListQuery(PageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<BookRepairResponse>>>;
