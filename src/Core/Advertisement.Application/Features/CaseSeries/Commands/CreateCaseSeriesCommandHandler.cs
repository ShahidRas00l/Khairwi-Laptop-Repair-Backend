using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Commands;

public class CreateCaseSeriesCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateCaseSeriesCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateCaseSeriesCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.CaseSeries
        {
            Name = request.Dto.Name,
            StoreId = identityService.GetStoreId(),
        };

        await unitOfWork.CaseSeriesRepository.AddAsync(entity);

        return OperationResult<bool>.SuccessResult(true);
    }
}
