using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Services;

public interface IDeviceLogService
{
    Task LogDeviceActionAsync(int deviceId, DeviceLogAction action, int? referenceId = null, string? notes = null, DateTime? purchaseDate = null, CancellationToken ct = default);
    Task LogBulkSaleAsync(int productId, int quantitySold, int? referenceId = null, CancellationToken ct = default);
    Task<bool> IsDeviceEligibleForLoggingAsync(int deviceId, CancellationToken ct = default);
}

public class DeviceLogService(IUnitOfWork unitOfWork, IIdentityService identityService) : IDeviceLogService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityService _identityService = identityService;

    public async Task LogDeviceActionAsync(int deviceId, DeviceLogAction action, int? referenceId = null, string? notes = null, DateTime? purchaseDate = null, CancellationToken ct = default)
    {
        if (!await IsDeviceEligibleForLoggingAsync(deviceId, ct))
            return;

        var user = await _unitOfWork.UserRepository.GetByIdAsync(_identityService.GetUserId());

        var deviceLog = new DeviceLog
        {
            DeviceId = deviceId,
            Action = action,
            ReferenceId = referenceId,
            Notes = notes,
            LoggedBy = _identityService.GetUserId(),
            LoggedByName = user?.FullName ?? "System",
            LoggedAt = DateTime.UtcNow,
            StoreId = _identityService.GetStoreId(),
            PurchaseDate = purchaseDate
        };

        await _unitOfWork.DeviceLogRepository.AddAsync(deviceLog, ct);
    }

    public async Task LogBulkSaleAsync(int productId, int quantitySold, int? referenceId = null, CancellationToken ct = default)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
        if (product == null || product.IsSerializedItem())
            return; // Only for non-serialized items

        // Get batches in FIFO order for logging
        var batches = await _unitOfWork.ProductStockRepository.GetByProductIdAsync(productId, ct);
        var user = await _unitOfWork.UserRepository.GetByIdAsync(_identityService.GetUserId());
        
        var remainingToLog = quantitySold;
        foreach (var batch in batches.Where(b => b.RemainingQuantity > 0).OrderBy(b => b.PurchasedDate))
        {
            if (remainingToLog <= 0) break;

            // Calculate how much was actually consumed from this batch
            var quantityFromBatch = Math.Min(batch.RemainingQuantity + batch.Quantity - batch.RemainingQuantity, remainingToLog);
            var actualConsumed = Math.Min(quantityFromBatch, remainingToLog);

            if (actualConsumed > 0)
            {
                var deviceLog = new DeviceLog
                {
                    DeviceId = productId,
                    Action = DeviceLogAction.SOLD,
                    ReferenceId = referenceId,
                    Notes = $"Bulk sale: {actualConsumed} unit(s) from batch purchased on {batch.PurchasedDate:yyyy-MM-dd}",
                    LoggedBy = _identityService.GetUserId(),
                    LoggedByName = user?.FullName ?? "System",
                    LoggedAt = DateTime.UtcNow,
                    StoreId = _identityService.GetStoreId(),
                    PurchaseDate = batch.PurchasedDate
                };

                await _unitOfWork.DeviceLogRepository.AddAsync(deviceLog, ct);
                remainingToLog -= actualConsumed;
            }
        }
    }

    public async Task<bool> IsDeviceEligibleForLoggingAsync(int deviceId, CancellationToken ct = default)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(deviceId);
        if (product?.Category == null)
            return false;

        // All categories can have device logging, but serialized and non-serialized have different rules:
        // - Serialized items: Log on ADDED, SOLD, RETURNED 
        // - Non-serialized items: Only log on SOLD (handled by LogBulkSaleAsync)
        return true;
    }
}