using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Queries.GetPaymentMethodLogs;

public class GetOrderPaymentMethodLogsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<GetOrderPaymentMethodLogsQuery, OperationResult<PaginatedResponse<OrderPaymentMethodLogResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<OrderPaymentMethodLogResponse>>> Handle(GetOrderPaymentMethodLogsQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.OrderPaymentMethodLogRepository.GetAllAsync(request.PageParameters, cancellationToken);
        return OperationResult<PaginatedResponse<OrderPaymentMethodLogResponse>>.SuccessResult(result);
    }
}