using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.ProductStocks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Queries;

public class GetProductStockBatchesWithVariantQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductStockBatchesWithVariantQuery, OperationResult<List<ProductStockBatchWithVariantDto>>>
{
    public async ValueTask<OperationResult<List<ProductStockBatchWithVariantDto>>> Handle(GetProductStockBatchesWithVariantQuery request, CancellationToken cancellationToken)
    {
        var stocks = await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(request.ProductId, request.VariantId, cancellationToken);

        var result = stocks
            .Where(s => s.RemainingQuantity > 0)
            .Select(s => new ProductStockBatchWithVariantDto
            {
                Id = s.Id,
                VariantId = s.VariantId,
                ModelName = s.Variant?.Model?.Name,
                ColorName = s.Variant?.Color?.Name,
                InvoiceNumber = s.InvoiceNumber,
                PurchasedDate = s.PurchasedDate,
                PurchasedPrice = s.PurchasedPrice,
                Quantity = s.Quantity,
                RemainingQuantity = s.RemainingQuantity
            })
            .ToList();

        return OperationResult<List<ProductStockBatchWithVariantDto>>.SuccessResult(result);
    }
}
