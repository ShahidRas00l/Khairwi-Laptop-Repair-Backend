using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Customers.Extensions;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Commands;

public class CreateCustomerCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateCustomerCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Dto.ToEntity(identityService.GetStoreId().Value);

        await unitOfWork.CustomerRepository.AddAsync(entity);

        return OperationResult<bool>.SuccessResult(true);
    }
}
