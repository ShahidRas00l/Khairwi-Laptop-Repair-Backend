using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Application.Models.ApiResult;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Queries.List;

public class ListApplicationApksQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) 
    : IRequestHandler<ListApplicationApksQuery, PaginatedResponse<ApplicationApkListResponse>>
{
    public async ValueTask<PaginatedResponse<ApplicationApkListResponse>> Handle(ListApplicationApksQuery request, CancellationToken cancellationToken)
    {
        var apks = await unitOfWork.ApplicationApkRepository.GetAllAsync(request.PageParameters.PageNumber, request.PageParameters.PageSize);
        var totalCount = await unitOfWork.ApplicationApkRepository.GetTotalCountAsync();

        var mappedApks = mapper.Map<List<ApplicationApkListResponse>>(apks);

        return new PaginatedResponse<ApplicationApkListResponse>(
            mappedApks,
            totalCount,
            request.PageParameters.PageNumber,
            request.PageParameters.PageSize
        );
    }
}
