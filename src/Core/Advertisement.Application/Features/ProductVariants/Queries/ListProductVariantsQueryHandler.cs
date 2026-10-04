using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.ProductVariants.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.ProductVariants.Queries;

public class ListProductVariantsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ListProductVariantsQuery, OperationResult<List<ProductVariantDto>>>
{
    public async ValueTask<OperationResult<List<ProductVariantDto>>> Handle(ListProductVariantsQuery request, CancellationToken cancellationToken)
    {
        var variants = await unitOfWork.ProductVariantRepository.GetByProductIdAsync(request.ProductId);
        var result = mapper.Map<List<ProductVariantDto>>(variants);
        return OperationResult<List<ProductVariantDto>>.SuccessResult(result);
    }
}
