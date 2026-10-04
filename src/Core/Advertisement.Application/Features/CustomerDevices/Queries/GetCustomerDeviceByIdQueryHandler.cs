using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public class GetCustomerDeviceByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetCustomerDeviceByIdQuery, OperationResult<CustomerDeviceResponse>>
{
    public async ValueTask<OperationResult<CustomerDeviceResponse>> Handle(GetCustomerDeviceByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CustomerDeviceRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<CustomerDeviceResponse>.FailureResult("Customer device not found");

        var response = mapper.Map<CustomerDeviceResponse>(entity);
        return OperationResult<CustomerDeviceResponse>.SuccessResult(response);
    }
}
