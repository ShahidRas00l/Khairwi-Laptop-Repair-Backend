using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.StoreDevices.Commands;

public class RegisterStoreDeviceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<RegisterStoreDeviceCommand, OperationResult<StoreDeviceResponse>>
{
    public async ValueTask<OperationResult<StoreDeviceResponse>> Handle(RegisterStoreDeviceCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.StoreDeviceRepository.GetByDeviceIdentifierAsync(request.Dto.DeviceIdentifier);

        if (entity == null)
        {
            entity = new StoreDevice
            {
                DeviceIdentifier = request.Dto.DeviceIdentifier,
                DeviceName = request.Dto.DeviceName,
                FriendlyName = request.Dto.FriendlyName ?? request.Dto.DeviceName,
                TerminalId = request.Dto.TerminalId,
                IsAssigned = false
            };

            await unitOfWork.StoreDeviceRepository.AddAsync(entity);
        }
        else
        {
            entity.DeviceName = request.Dto.DeviceName;
            entity.FriendlyName = request.Dto.FriendlyName ?? entity.FriendlyName ?? request.Dto.DeviceName;
            entity.TerminalId = request.Dto.TerminalId ?? entity.TerminalId;

            await unitOfWork.StoreDeviceRepository.UpdateAsync(entity);
        }

        var response = mapper.Map<StoreDeviceResponse>(entity);
        return OperationResult<StoreDeviceResponse>.SuccessResult(response);
    }
}