using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.StoreDevices.Commands;

public class AssignStoreDeviceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AssignStoreDeviceCommand, OperationResult<StoreDeviceResponse>>
{
    public async ValueTask<OperationResult<StoreDeviceResponse>> Handle(AssignStoreDeviceCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.StoreDeviceRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<StoreDeviceResponse>.FailureResult("Store device not found");

        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.Dto.StoreId);
        if (store == null)
            return OperationResult<StoreDeviceResponse>.FailureResult("Store not found");

        entity.StoreId = request.Dto.StoreId;
        entity.IsAssigned = true;
        entity.FriendlyName = request.Dto.FriendlyName ?? entity.FriendlyName;
        entity.TerminalId = request.Dto.TerminalId ?? entity.TerminalId;

        await unitOfWork.StoreDeviceRepository.UpdateAsync(entity);

        var response = mapper.Map<StoreDeviceResponse>(entity);
        return OperationResult<StoreDeviceResponse>.SuccessResult(response);
    }
}