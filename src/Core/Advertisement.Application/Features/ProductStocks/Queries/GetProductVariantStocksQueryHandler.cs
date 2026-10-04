using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.ProductStocks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Queries;

public class GetProductVariantStocksQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductVariantStocksQuery, OperationResult<List<ProductVariantStockDto>>>
{
    public async ValueTask<OperationResult<List<ProductVariantStockDto>>> Handle(GetProductVariantStocksQuery request, CancellationToken cancellationToken)
    {
        var variants = await unitOfWork.ProductVariantRepository.GetByProductIdAsync(request.ProductId);
        var stocks = await unitOfWork.ProductStockRepository.GetByProductIdAsync(request.ProductId, cancellationToken);

        var result = variants.Select(variant => new ProductVariantStockDto
        {
            VariantId = variant.Id,
            ModelName = variant.Model?.Name ?? string.Empty,
            ColorName = variant.Color?.Name ?? string.Empty,
            Make = variant.Model?.Make ?? Domain.Enums.Make.Apple,
            TotalStock = stocks.Where(s => s.VariantId == variant.Id).Sum(s => s.RemainingQuantity)
        }).ToList();

        return OperationResult<List<ProductVariantStockDto>>.SuccessResult(result);
    }
}
