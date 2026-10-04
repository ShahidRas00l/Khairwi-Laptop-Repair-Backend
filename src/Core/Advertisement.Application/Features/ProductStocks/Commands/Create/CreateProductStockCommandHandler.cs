using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Commands.Create;

public class CreateProductStockCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateProductStockCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateProductStockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await unitOfWork.ProductRepository.GetByIdAsync(request.ProductStock.ProductId);
            if (product == null)
            {
                return OperationResult<bool>.NotFoundResult($"Product with ID {request.ProductStock.ProductId} not found");
            }

            // Only allow non-serialized items for batch stock addition
            if (product.IsSerializedItem())
            {
                return OperationResult<bool>.FailureResult($"Product '{product.Name}' is a serialized item. Serialized items cannot be added through batch stock addition. Please add them individually through the product creation process.");
            }

            if (!product.IsNonSerializedItem())
            {
                return OperationResult<bool>.FailureResult($"Product '{product.Name}' is not a valid non-serialized item for batch addition.");
            }

            var storeId = identityService.GetStoreId();
            var existingStocks = request.ProductStock.VariantId.HasValue
                ? await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(request.ProductStock.ProductId, request.ProductStock.VariantId, cancellationToken, storeId)
                : await unitOfWork.ProductStockRepository.GetByProductIdAsync(request.ProductStock.ProductId, cancellationToken, storeId);

            var previousQuantity = existingStocks.Sum(stock => stock.RemainingQuantity);

            // Create bulk stock entry for non-serialized item
            var bulkStock = new ProductStock
            {
                ProductId = request.ProductStock.ProductId,
                VariantId = request.ProductStock.VariantId, // Include color for variant tracking
                InvoiceNumber = request.ReferenceNumber,
                PurchasedDate = request.ProductStock.PurchasedDate,
                PurchasedPrice = request.ProductStock.PurchasedPrice,
                Quantity = request.ProductStock.Quantity,
                RemainingQuantity = request.ProductStock.Quantity,
                StoreId = storeId
            };

            // Add the stock entry
            await unitOfWork.ProductStockRepository.AddAsync(bulkStock, cancellationToken);

            // Record a batch-level adjustment log for traceability
            var adjustment = new StockAdjustment
            {
                ProductId = product.Id,
                ProductStockId = bulkStock.Id,
                TargetPurchaseDate = bulkStock.PurchasedDate,
                Quantity = bulkStock.Quantity,
                PreviousQuantity = previousQuantity,
                NewQuantity = previousQuantity + bulkStock.Quantity,
                Type = StockAdjustmentType.Increase,
                Reason = string.IsNullOrWhiteSpace(request.ReferenceNumber)
                    ? $"New batch stock added for product '{product.Name}'."
                    : $"New batch stock added for invoice '{request.ReferenceNumber}'.",
                AdjustedById = identityService.GetUserId(),
                AdjustmentDateTime = DateTime.UtcNow,
                StoreId = storeId
            };

            // Update product stock count
            product.Stock = adjustment.NewQuantity;
            product.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.ProductRepository.UpdateAsync(product);

            await unitOfWork.StockAdjustmentRepository.CreateAsync(adjustment);

            return OperationResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return OperationResult<bool>.FailureResult($"Error adding product stock: {ex.Message}");
        }
    }
}