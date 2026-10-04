using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.StockAdjustments.Commands.Create;

public class CreateStockAdjustmentCommandHandler(
    IUnitOfWork unitOfWork, 
    IIdentityService identityService,
    IDeviceLogService deviceLogService) : IRequestHandler<CreateStockAdjustmentCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateStockAdjustmentCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.ProductId);
        if (product == null)
            return OperationResult<bool>.FailureResult("Product not found");

        var previousQty = product.Stock;
        var type = (StockAdjustmentType)request.Type;
        ProductStock? targetBatch = null;

        // Handle batch-specific adjustments for non-serialized items
        if (product.IsNonSerializedItem() && request.TargetPurchaseDate.HasValue)
        {
            var batches = await unitOfWork.ProductStockRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
            targetBatch = batches.FirstOrDefault(b => b.PurchasedDate.Date == request.TargetPurchaseDate.Value.Date);
            
            if (targetBatch == null)
                return OperationResult<bool>.FailureResult($"No stock batch found for purchase date {request.TargetPurchaseDate:yyyy-MM-dd}");

            // Adjust the specific batch
            if (type == StockAdjustmentType.Increase)
            {
                targetBatch.RemainingQuantity += request.Quantity;
                targetBatch.Quantity += request.Quantity;
            }
            else
            {
                if (targetBatch.RemainingQuantity < request.Quantity)
                    return OperationResult<bool>.FailureResult("Insufficient stock in the target batch");
                
                targetBatch.RemainingQuantity -= request.Quantity;
                targetBatch.Quantity -= request.Quantity;
            }

            await unitOfWork.ProductStockRepository.UpdateAsync(targetBatch);
            
            // Recalculate total product stock from all batches
            var allBatches = await unitOfWork.ProductStockRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
            product.Stock = allBatches.Sum(b => b.RemainingQuantity);
        }
        else
        {
            // General stock adjustment (for serialized items or when no specific date is provided)
            if (type == StockAdjustmentType.Increase)
            {
                product.Stock = previousQty + request.Quantity;
            }
            else
            {
                if (previousQty < request.Quantity)
                    return OperationResult<bool>.FailureResult("Insufficient stock to decrease");
                product.Stock = previousQty - request.Quantity;
            }
        }

        product.ModifiedDate = DateTime.UtcNow;
        await unitOfWork.ProductRepository.UpdateAsync(product);

        // Create adjustment record
        var entity = new StockAdjustment
        {
            ProductId = request.ProductId,
            ProductStockId = targetBatch?.Id,
            TargetPurchaseDate = request.TargetPurchaseDate,
            Quantity = request.Quantity,
            PreviousQuantity = previousQty,
            NewQuantity = product.Stock,
            Type = type,
            Reason = request.Reason,
            AdjustedById = identityService.GetUserId(),
            AdjustmentDateTime = DateTime.UtcNow,
            StoreId = identityService.GetStoreId()
        };

        await unitOfWork.StockAdjustmentRepository.CreateAsync(entity);

        // Log adjustment for serialized items
        if (product.IsSerializedItem())
        {
            var action = type == StockAdjustmentType.Increase ? 
                Domain.Enums.DeviceLogAction.ADDED : 
                Domain.Enums.DeviceLogAction.RETURNED;
                
            await deviceLogService.LogDeviceActionAsync(
                request.ProductId,
                action,
                entity.Id,
                $"Stock adjustment: {type} {request.Quantity} unit(s) - {request.Reason ?? "Manual adjustment"}",
                targetBatch?.PurchasedDate,
                cancellationToken);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
