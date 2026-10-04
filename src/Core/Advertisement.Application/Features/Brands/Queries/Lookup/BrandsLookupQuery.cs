using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Brands.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Brands.Queries.Lookup;

public record BrandsLookupQuery(int? StoreId) : IRequest<OperationResult<List<BrandResponse>>>
{
}
public class BrandsLookupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService) : IRequestHandler<BrandsLookupQuery, OperationResult<List<BrandResponse>>>
{
    public async ValueTask<OperationResult<List<BrandResponse>>> Handle(BrandsLookupQuery request, CancellationToken cancellationToken)
    {
        var brands = await unitOfWork.BrandRepository.GetAllAsync(request.StoreId ?? identityService.GetStoreId().Value);

        var departmentResponses = mapper.Map<List<BrandResponse>>(brands);

        return OperationResult<List<BrandResponse>>.SuccessResult(departmentResponses);
    }
}
