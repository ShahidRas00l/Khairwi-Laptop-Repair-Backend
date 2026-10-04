using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Queries.GetPaymentMethodLogs;

public record GetOrderPaymentMethodLogsQuery(OrderPaymentMethodLogPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<OrderPaymentMethodLogResponse>>>;