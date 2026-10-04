using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Features.CustomerDevices.Extensions;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public class CreateCustomerDeviceCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService, IMapper mapper) : IRequestHandler<CreateCustomerDeviceCommand, OperationResult<CustomerDeviceResponse>>
{
    public async ValueTask<OperationResult<CustomerDeviceResponse>> Handle(CreateCustomerDeviceCommand request, CancellationToken cancellationToken)
    {
        // Verify customer exists
        var customer = await unitOfWork.CustomerRepository.GetByIdAsync(request.Dto.CustomerId);
        if (customer == null)
            return OperationResult<CustomerDeviceResponse>.FailureResult("Customer not found");

        var storeId = identityService.GetStoreId();
        var number = $"LR{DateTime.Now:yyyyMMddHHmmss}{storeId}";

        var entity = request.Dto.ToEntity(storeId.Value, number);
        entity.Customer = customer;

        await unitOfWork.CustomerDeviceRepository.AddAsync(entity);

        var response = mapper.Map<CustomerDeviceResponse>(entity);
        return OperationResult<CustomerDeviceResponse>.SuccessResult(response);
    }
}
