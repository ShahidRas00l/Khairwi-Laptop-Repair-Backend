using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.ProductVariants.Commands;

public class CreateProductVariantsCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateProductVariantsCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateProductVariantsCommand request, CancellationToken cancellationToken)
    {
        var toAdd = new List<ProductVariant>();
        var existingVariants = await unitOfWork.ProductVariantRepository.GetByProductIdAsync(request.ProductId);
        var existingSet = existingVariants
            .Select(v => (v.ColorId, v.ModelId))
            .ToHashSet();

        foreach (var dto in request.Variants)
        {
            if (!existingSet.Contains((dto.ColorId, dto.ModelId)))
            {
                toAdd.Add(new ProductVariant
                {
                    ProductId = request.ProductId,
                    ColorId = dto.ColorId,
                    ModelId = dto.ModelId
                });
            }
        }
        if (toAdd.Count > 0)
            await unitOfWork.ProductVariantRepository.AddRangeAsync(toAdd);

        return OperationResult<bool>.SuccessResult(true);
    }
}
