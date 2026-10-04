using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Stores.Dtos;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public class StoreLookupQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<StoreLookupQuery, List<StoreLookupResponse>>
{
    public async ValueTask<List<StoreLookupResponse>> Handle(StoreLookupQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.StoreRepository.GetLookupAsync();
    }
}
