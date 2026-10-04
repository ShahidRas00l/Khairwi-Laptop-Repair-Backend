using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Commands;

public class RemoveTerminalAssignmentCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RemoveTerminalAssignmentCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(RemoveTerminalAssignmentCommand request, CancellationToken cancellationToken)
    {
        var terminal = await unitOfWork.StoreTerminalRepository.GetByIdAsync(request.Id);
        if (terminal == null)
            return OperationResult<bool>.FailureResult("Assigned terminal not found");

        await unitOfWork.StoreTerminalRepository.DeleteAsync(terminal);
        return OperationResult<bool>.SuccessResult(true);
    }
}
