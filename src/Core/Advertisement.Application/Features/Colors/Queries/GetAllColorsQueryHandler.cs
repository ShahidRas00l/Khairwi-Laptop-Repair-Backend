using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Colors.Queries;

public class GetAllColorsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetAllColorsQuery, OperationResult<List<ColorDto>>>
{
    public async ValueTask<OperationResult<List<ColorDto>>> Handle(GetAllColorsQuery request, CancellationToken cancellationToken)
    {
        var colors = await unitOfWork.ColorRepository.GetAllAsync();
        var result = mapper.Map<List<ColorDto>>(colors);
        return OperationResult<List<ColorDto>>.SuccessResult(result);
    }
}
