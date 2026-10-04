using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Enums;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public class CreateBookRepairCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService, IMapper mapper)
    : IRequestHandler<CreateBookRepairCommand, OperationResult<BookRepairResponse>>
{
    public async ValueTask<OperationResult<BookRepairResponse>> Handle(CreateBookRepairCommand request, CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId();

        var entity = mapper.Map<Domain.Entities.BookRepair>(request.Dto);
        entity.Status = request.Dto.Status ?? BookRepairStatus.Pending;
        entity.StoreId = storeId;
        entity.Number = $"BR{DateTime.Now:yyyyMMddHHmmss}{storeId}";

        await unitOfWork.BookRepairRepository.AddAsync(entity);

        var response = mapper.Map<BookRepairResponse>(entity);
        return OperationResult<BookRepairResponse>.SuccessResult(response);
    }
}
