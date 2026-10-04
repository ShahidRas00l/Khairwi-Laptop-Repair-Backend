using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Returns.Queries.Get;

public class GetReturnQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetReturnQuery, OperationResult<ReturnDetailsResponse>>
{
    public async ValueTask<OperationResult<ReturnDetailsResponse>> Handle(GetReturnQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.ReturnRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<ReturnDetailsResponse>.FailureResult("Return not found");

        var response = new ReturnDetailsResponse
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            OrderNumber = entity.Order?.Number ?? string.Empty,
            TotalRefundAmount = entity.TotalRefundAmount,
            CashRefundAmount = entity.CashRefundAmount,
            CardRefundAmount = entity.CardRefundAmount,
            ReturnedByName = entity.ReturnedBy?.FullName ?? string.Empty,
            Notes = entity.Notes,
            CreatedTime = entity.CreatedTime,
            FullReturned = entity.FullReturned,
            Items = [.. entity.Items.Select(i => new ReturnItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Quantity = i.Quantity,
                RefundAmount = i.RefundAmount,
                Reason = i.Reason
            })]
        };

        return OperationResult<ReturnDetailsResponse>.SuccessResult(response);
    }
}
