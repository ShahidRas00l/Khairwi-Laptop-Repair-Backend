using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Queries.Get;

public record GetOrderQuery(string Number) : IRequest<OperationResult<OrderDetailsResponse>>
{
}
public class GetInvoiceQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrderQuery, OperationResult<OrderDetailsResponse>>
{
    public async ValueTask<OperationResult<OrderDetailsResponse>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var response = await unitOfWork.OrderRepository.GetAsync(request.Number);

        if (response is null)
            return OperationResult<OrderDetailsResponse>.FailureResult("Invoice not found");

        return OperationResult<OrderDetailsResponse>.SuccessResult(response);
    }
}
