using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Categories.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Categories.Queries.Lookup;

public record CategoriesLookupQuery(int? StoreId) : IRequest<OperationResult<List<CategoryResponse>>>
{
}
public class CategoriesLookupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService) : IRequestHandler<CategoriesLookupQuery, OperationResult<List<CategoryResponse>>>
{
    public async ValueTask<OperationResult<List<CategoryResponse>>> Handle(CategoriesLookupQuery request, CancellationToken cancellationToken)
    {
        var storeId = request.StoreId ?? identityService.GetStoreId().Value;
        var list = await unitOfWork.CategoryRepository.GetAllAsync(storeId);

        var response = mapper.Map<List<CategoryResponse>>(list);

        return OperationResult<List<CategoryResponse>>.SuccessResult(response);
    }
}
