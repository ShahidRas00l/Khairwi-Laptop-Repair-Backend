using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Commands;

public class CreateCaseTypeCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateCaseTypeCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateCaseTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.CaseType
        {
            Name = request.Dto.Name,
            StoreId = identityService.GetStoreId(),
        };

        await unitOfWork.CaseTypeRepository.AddAsync(entity);

        return OperationResult<bool>.SuccessResult(true);
    }
}
