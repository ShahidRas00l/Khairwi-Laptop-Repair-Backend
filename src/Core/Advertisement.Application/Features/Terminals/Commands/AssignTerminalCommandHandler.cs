using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Commands;

public class AssignTerminalCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AssignTerminalCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(AssignTerminalCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.StoreId);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");

        var terminal = await unitOfWork.StoreTerminalRepository.GetByDojoTerminalIdAsync(request.DojoTerminalId);
        if (terminal != null)
        {
            terminal.StoreId = request.StoreId;
            terminal.Tid = request.Tid;
            terminal.Status = request.Status;
            await unitOfWork.StoreTerminalRepository.UpdateAsync(terminal);
            return OperationResult<bool>.SuccessResult(true);
        }

        terminal = new StoreTerminal
        {
            DojoTerminalId = request.DojoTerminalId,
            Tid = request.Tid,
            Status = request.Status,
            StoreId = request.StoreId
        };
        await unitOfWork.StoreTerminalRepository.AddAsync(terminal);
        return OperationResult<bool>.SuccessResult(true);
    }
}
