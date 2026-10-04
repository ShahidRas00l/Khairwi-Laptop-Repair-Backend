using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StockAdjustments.Queries.List;

public record StockAdjustmentsListQuery(StockAdjustmentPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<StockAdjustmentResponse>>>;
