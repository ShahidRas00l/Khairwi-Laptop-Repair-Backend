using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Commands;

public class UpdateCaseSeriesCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCaseSeriesCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCaseSeriesCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CaseSeriesRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("CaseSeries not found");
      
        entity.Name = request.Dto.Name;
        await unitOfWork.CaseSeriesRepository.UpdateAsync(entity);
      
        return OperationResult<bool>.SuccessResult(true);
    }
}
