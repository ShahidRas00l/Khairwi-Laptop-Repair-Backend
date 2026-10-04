using Advertisement.Application.Features.Models.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Contracts.Persistence;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Models.Queries;

public class GetAllModelsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllModelsQuery, OperationResult<List<ModelDto>>>
{
    public async ValueTask<OperationResult<List<ModelDto>>> Handle(GetAllModelsQuery request, CancellationToken cancellationToken)
    {
        var models = await unitOfWork.ModelRepository.GetAllAsync();
        var result = mapper.Map<List<ModelDto>>(models);
        return OperationResult<List<ModelDto>>.SuccessResult(result);
    }
}
