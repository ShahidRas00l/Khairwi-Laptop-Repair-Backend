using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Queries.GetTransferLogs;

public record GetWalkInPurchaseTransferLogsQuery(WalkInPurchaseTransferLogPageParameters PageParameters) 
    : IRequest<OperationResult<PaginatedResponse<WalkInPurchaseTransferLogResponse>>>;
