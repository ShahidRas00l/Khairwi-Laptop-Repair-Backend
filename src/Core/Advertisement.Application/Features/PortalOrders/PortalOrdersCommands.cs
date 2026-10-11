using Advertisement.Application.Common;
using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PortalOrders;

public record CreatePortalOrderCommand(CreateOrderCommand Command) : IRequest<OperationResult<OrderDetailsResponse>>;

public record CancelPortalOrderCommand(int OrderId) : IRequest<OperationResult<bool>>;

public record PortalOrdersListQuery(PageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<OrderListResponse>>>;

public record GetPortalOrderQuery(string Number) : IRequest<OperationResult<OrderDetailsResponse>>;
