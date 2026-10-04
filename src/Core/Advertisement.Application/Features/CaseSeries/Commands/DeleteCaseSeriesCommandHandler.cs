using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Commands;

public class DeleteCaseSeriesCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCaseSeriesCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCaseSeriesCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CaseSeriesRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("CaseSeries not found");
        await unitOfWork.CaseSeriesRepository.DeleteAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
