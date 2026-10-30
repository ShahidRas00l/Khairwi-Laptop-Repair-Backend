using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Commands;

public class AddCasesProductStockCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<AddCasesProductStockCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(AddCasesProductStockCommand request, CancellationToken cancellationToken)
    {
        // Get the product
        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.ProductId);
        if (product == null)
            return OperationResult<bool>.FailureResult("Product not found");

        var existingStocks = await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(request.ProductId, ct: cancellationToken);
        var previousQuantity = existingStocks.Sum(ps => ps.RemainingQuantity);

        // Add ProductStock entries for each variant
        var stocksToAdd = new List<ProductStock>();
        foreach (var variant in request.Variants)
        {
            stocksToAdd.Add(new ProductStock
            {
                ProductId = request.ProductId,
                VariantId = variant.VariantId,
                InvoiceNumber = request.ReferenceNumber,
                PurchasedDate = request.PurchaseDate,
                PurchasedPrice = request.PurchasePrice,
                Quantity = variant.Stock,
                RemainingQuantity = variant.Stock,
                StoreId = product.StoreId
            });
        }

        if (stocksToAdd.Count > 0)
            await unitOfWork.ProductStockRepository.AddRangeAsync(stocksToAdd, cancellationToken);

        // Get all product stocks for this product (using GetByProductIdWithVariantAsync which returns all records)
        var allProductStocks = await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(request.ProductId, ct: cancellationToken);
        product.Stock = allProductStocks.Sum(ps => ps.RemainingQuantity);
        product.ModifiedDate = DateTime.UtcNow;
        // Update product with new total stock
        await unitOfWork.ProductRepository.UpdateAsync(product);

        // Record an adjustment per added batch so cases stock shows in the Adjustments audit trail
        foreach (var stock in stocksToAdd)
        {
            var adjustment = new StockAdjustment
            {
                ProductId = product.Id,
                ProductStockId = stock.Id,
                TargetPurchaseDate = stock.PurchasedDate,
                Quantity = stock.Quantity,
                PreviousQuantity = previousQuantity,
                NewQuantity = previousQuantity + stock.Quantity,
                Type = StockAdjustmentType.Increase,
                Reason = $"New batch stock added for invoice '{request.ReferenceNumber}'.",
                AdjustedById = identityService.GetUserId(),
                AdjustmentDateTime = DateTime.UtcNow,
                StoreId = stock.StoreId
            };

            await unitOfWork.StockAdjustmentRepository.CreateAsync(adjustment);
            previousQuantity = adjustment.NewQuantity;
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
