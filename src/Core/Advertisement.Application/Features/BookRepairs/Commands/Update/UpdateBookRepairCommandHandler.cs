using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public class UpdateBookRepairCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBookRepairCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateBookRepairCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.BookRepairRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Book repair not found");

        entity.Update(
            request.Dto.Name,
            request.Dto.Contact,
            request.Dto.Make,
            request.Dto.Model,
            request.Dto.Imei,
            request.Dto.DescriptionOfFault,
            request.Dto.DeviceName,
            request.Dto.AgreedAmount,
            request.Dto.DepositAmount,
            request.Dto.RemainingAmount,
            request.Dto.Status);

        await unitOfWork.BookRepairRepository.UpdateAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
