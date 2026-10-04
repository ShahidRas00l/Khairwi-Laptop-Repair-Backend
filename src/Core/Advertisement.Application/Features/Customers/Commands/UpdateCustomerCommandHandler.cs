using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Customers.Extensions;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Commands;

public class UpdateCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CustomerRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Customer not found");
      
        entity.UpdateFromDto(request.Dto);
        
        await unitOfWork.CustomerRepository.UpdateAsync(entity);
      
        return OperationResult<bool>.SuccessResult(true);
    }
}
