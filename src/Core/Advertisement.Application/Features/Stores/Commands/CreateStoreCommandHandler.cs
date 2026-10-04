using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class CreateStoreCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateStoreCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
    {
        var store = mapper.Map<Store>(request.Store);
        await unitOfWork.StoreRepository.AddAsync(store);
        return OperationResult<bool>.SuccessResult(true);
    }
}
