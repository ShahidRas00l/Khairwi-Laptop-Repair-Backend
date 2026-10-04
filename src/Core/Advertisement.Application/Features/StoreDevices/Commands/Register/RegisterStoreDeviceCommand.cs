using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StoreDevices.Commands;

public record RegisterStoreDeviceCommand(RegisterStoreDeviceDto Dto) : IRequest<OperationResult<StoreDeviceResponse>>;