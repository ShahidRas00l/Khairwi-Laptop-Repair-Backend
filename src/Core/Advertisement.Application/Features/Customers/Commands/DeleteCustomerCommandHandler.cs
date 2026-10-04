using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Commands;

public class DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CustomerRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Customer not found");
        await unitOfWork.CustomerRepository.DeleteAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
