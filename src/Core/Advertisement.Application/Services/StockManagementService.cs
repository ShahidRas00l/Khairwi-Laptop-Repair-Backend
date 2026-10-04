using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Services;

public interface IStockManagementService
{
    Task<bool> IsSerializedItemAsync(int productId, CancellationToken ct = default);
    Task<bool> IsNonSerializedItemAsync(int productId, CancellationToken ct = default);
    Task ProcessStockAdditionAsync(int productId, int quantity, decimal purchasedPrice, string? invoiceNumber = null, int? variantId = null, CancellationToken ct = default);
    Task ProcessStockDeductionAsync(Product product, int quantity, CancellationToken ct = default);
    Task ProcessNonSerializedSaleAsync(Product product, int quantity, int? orderId, string orderNumber, int? variantId = null, CancellationToken ct = default, int? storeId = null);
    Task<List<ProductStock>> GetActiveStockBatchesAsync(int productId, CancellationToken ct = default, int? storeId = null);
    Task<List<ProductStock>> GetActiveStockBatchesByVariantAsync(int productId, int? variantId, CancellationToken ct = default, int? storeId = null);
}

public class StockManagementService(IUnitOfWork unitOfWork, IIdentityService identityService) : IStockManagementService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityService _identityService = identityService;

    public async Task<bool> IsSerializedItemAsync(int productId, CancellationToken ct = default)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
        if (product?.Category == null)
            return false;

        // Serialized items: Mobile=1, Laptop=2, Tablet=3
        return product.Category.MainCategory == MainCategory.Mobile ||
               product.Category.MainCategory == MainCategory.Laptop ||
               product.Category.MainCategory == MainCategory.Tablet;
    }

    public async Task<bool> IsNonSerializedItemAsync(int productId, CancellationToken ct = default)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
        if (product?.Category == null)
            return false;

        // Non-serialized items: Accessories=4, Case=5, Others=6
        return product.Category.MainCategory == MainCategory.Accessories ||
               product.Category.MainCategory == MainCategory.Case ||
               product.Category.MainCategory == MainCategory.Others;
    }

    public async Task ProcessStockAdditionAsync(int productId, int quantity, decimal purchasedPrice, string? invoiceNumber = null, int? variantId = null, CancellationToken ct = default)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
        if (product == null)
            return;

        if (await IsSerializedItemAsync(productId, ct))
        {
            // For serialized items, each item should be added with quantity = 1
            for (int i = 0; i < quantity; i++)
            {
                var stockEntry = new ProductStock
                {
                    ProductId = productId,
                    VariantId = variantId,
                    InvoiceNumber = invoiceNumber,
                    PurchasedDate = DateTime.UtcNow,
                    PurchasedPrice = purchasedPrice,
                    Quantity = 1,
                    RemainingQuantity = 1
                };
                await _unitOfWork.ProductStockRepository.AddAsync(stockEntry, ct);
            }
        }
        else if (await IsNonSerializedItemAsync(productId, ct))
        {
            var stockEntry = new ProductStock
            {
                ProductId = productId,
                VariantId = variantId,
                InvoiceNumber = invoiceNumber,
                PurchasedDate = DateTime.UtcNow,
                PurchasedPrice = purchasedPrice,
                Quantity = quantity,
                RemainingQuantity = quantity
            };
            await _unitOfWork.ProductStockRepository.AddAsync(stockEntry, ct);
        }

        // Update total stock in product table
        product.Stock += quantity;
        await _unitOfWork.ProductRepository.UpdateAsync(product);
    }

    public async Task ProcessStockDeductionAsync(Product product, int quantity, CancellationToken ct = default)
    {
        if (product == null)
            return;

        var remainingToDeduct = quantity;

        if (product.IsSerializedItem())
        {
            // For serialized items, just reduce the product stock (handled in CreateOrderCommandHandler)
            // This method shouldn't be called for serialized items, but included for completeness
            product.Stock = Math.Max(0, product.Stock - remainingToDeduct);
            await _unitOfWork.ProductRepository.UpdateAsync(product);
        }
        else if (product.IsNonSerializedItem())
        {
            // For non-serialized items, use FIFO based on purchase date
            var stockBatches = await GetActiveStockBatchesAsync(product.Id, ct);
            var batchesToDelete = new List<ProductStock>();

            foreach (var batch in stockBatches.Where(b => b.RemainingQuantity > 0).OrderBy(b => b.PurchasedDate))
            {
                if (remainingToDeduct <= 0) break;

                var deductFromBatch = Math.Min(batch.RemainingQuantity, remainingToDeduct);
                batch.RemainingQuantity -= deductFromBatch;
                remainingToDeduct -= deductFromBatch;

                if (batch.RemainingQuantity == 0)
                {
                    // Mark batch for deletion if no stock remaining
                    batchesToDelete.Add(batch);
                }
                else
                {
                    await _unitOfWork.ProductStockRepository.UpdateAsync(batch);
                }
            }

            // Delete empty batches
            foreach (var emptyBatch in batchesToDelete)
            {
                await _unitOfWork.ProductStockRepository.DeleteAsync(emptyBatch);
            }

            // Update total stock in product table
            var remainingBatches = await GetActiveStockBatchesAsync(product.Id, ct);
            product.Stock = remainingBatches.Sum(b => b.RemainingQuantity);
            await _unitOfWork.ProductRepository.UpdateAsync(product);
        }
    }

    public async Task ProcessNonSerializedSaleAsync(Product product, int quantity, int? orderId, string orderNumber, int? variantId = null, CancellationToken ct = default, int? storeId = null)
    {
        if (product == null || !product.IsNonSerializedItem())
            return;

        var effectiveStoreId = storeId ?? _identityService.GetStoreId();

        List<ProductStock> stockBatches;
        if (variantId.HasValue)
        {
            stockBatches = await GetActiveStockBatchesByVariantAsync(product.Id, variantId, ct, effectiveStoreId);
        }
        else
        {
            stockBatches = await GetActiveStockBatchesAsync(product.Id, ct, effectiveStoreId);
        }

        var user = await _unitOfWork.UserRepository.GetByIdAsync(_identityService.GetUserId());
        var batchesToDelete = new List<ProductStock>();
        var remainingToDeduct = quantity;

        // Process each batch in FIFO order (oldest first)
        foreach (var batch in stockBatches.Where(b => b.RemainingQuantity > 0).OrderBy(b => b.PurchasedDate))
        {
            if (remainingToDeduct <= 0) break;

            var deductFromBatch = Math.Min(batch.RemainingQuantity, remainingToDeduct);
            batch.RemainingQuantity -= deductFromBatch;
            remainingToDeduct -= deductFromBatch;

            // Create detailed log entry for this batch
            var variantInfo = batch.VariantId.HasValue ? $" (VariantId: {batch.VariantId})" : "";
            var deviceLog = new DeviceLog
            {
                DeviceId = product.Id,
                Action = DeviceLogAction.SOLD,
                ReferenceId = orderId,
                Notes = $"Bulk sale: {deductFromBatch} unit(s){variantInfo} from batch purchased on {batch.PurchasedDate:yyyy-MM-dd} (Invoice: {batch.InvoiceNumber ?? "N/A"}) via order {orderNumber}",
                LoggedBy = _identityService.GetUserId(),
                LoggedByName = user?.FullName ?? "System",
                LoggedAt = DateTime.UtcNow,
                StoreId = effectiveStoreId,
                PurchaseDate = batch.PurchasedDate
            };

            await _unitOfWork.DeviceLogRepository.AddAsync(deviceLog, ct);

            if (batch.RemainingQuantity == 0)
            {
                // Mark batch for deletion if no stock remaining
                batchesToDelete.Add(batch);
            }
            else
            {
                await _unitOfWork.ProductStockRepository.UpdateAsync(batch, ct);
            }
        }

        // Delete empty batches
        foreach (var emptyBatch in batchesToDelete)
        {
            await _unitOfWork.ProductStockRepository.DeleteAsync(emptyBatch, ct);
        }

        // Update total stock in product table
        var remainingBatches = await GetActiveStockBatchesAsync(product.Id, ct, effectiveStoreId);
        product.Stock = remainingBatches.Sum(b => b.RemainingQuantity);

        await _unitOfWork.ProductRepository.UpdateAsync(product);

        // Throw error if not enough stock was available
        if (remainingToDeduct > 0)
        {
            var variantDescription = variantId.HasValue ? $" for variantId '{variantId}'" : "";
            throw new InvalidOperationException($"Not enough stock{variantDescription} available for product '{product.Name}'. Requested: {quantity}, Available: {quantity - remainingToDeduct}");
        }
    }

    public async Task<List<ProductStock>> GetActiveStockBatchesAsync(int productId, CancellationToken ct = default, int? storeId = null)
    {
        return await _unitOfWork.ProductStockRepository.GetByProductIdAsync(productId, ct, storeId);
    }

    public async Task<List<ProductStock>> GetActiveStockBatchesByVariantAsync(int productId, int? variantId, CancellationToken ct = default, int? storeId = null)
    {
        var allBatches = await _unitOfWork.ProductStockRepository.GetByProductIdAsync(productId, ct, storeId);

        if (!variantId.HasValue)
        {
            // Return batches with no variant specified
            return [.. allBatches.Where(b => !b.VariantId.HasValue)];
        }

        // Return batches matching the specified variant
        return [.. allBatches.Where(b => b.VariantId == variantId)];
    }
}