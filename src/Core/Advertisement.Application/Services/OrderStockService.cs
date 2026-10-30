using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Services;

public sealed record StockRestoreLine(int ProductId, int Quantity, decimal PurchasedPrice);

public interface IOrderStockService
{
    /// <summary>Puts every item quantity of an order back into stock.</summary>
    Task RestoreFullOrderAsync(Order order, int referenceId, string reason, CancellationToken ct = default);

    /// <summary>Puts the supplied quantities back into stock (used by partial returns).</summary>
    Task RestoreStockAsync(Order order, IReadOnlyCollection<StockRestoreLine> lines, int referenceId, string reason, CancellationToken ct = default);
}

public class OrderStockService(IUnitOfWork unitOfWork, IDeviceLogService deviceLogService) : IOrderStockService
{
    public async Task RestoreFullOrderAsync(Order order, int referenceId, string reason, CancellationToken ct = default)
    {
        var items = order.Items.Count > 0
            ? order.Items
            : await unitOfWork.OrderRepository.GetItemsAsync(order.Id);

        // Items already restocked through a return must not be put back twice
        var existingReturns = await unitOfWork.ReturnRepository.GetByOrderIdAsync(order.Id);
        var alreadyReturnedByProduct = existingReturns
            .SelectMany(r => r.Items)
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var lines = items
            .GroupBy(i => new { i.ProductId, i.PurchasedPrice })
            .Select(g =>
            {
                alreadyReturnedByProduct.TryGetValue(g.Key.ProductId, out var alreadyReturned);
                return new StockRestoreLine(g.Key.ProductId, Math.Max(0, g.Sum(x => x.Quantity) - alreadyReturned), g.Key.PurchasedPrice);
            })
            .ToList();

        await RestoreStockAsync(order, lines, referenceId, reason, ct);
    }

    public async Task RestoreStockAsync(Order order, IReadOnlyCollection<StockRestoreLine> lines, int referenceId, string reason, CancellationToken ct = default)
    {
        foreach (var line in lines.Where(l => l.Quantity > 0))
        {
            var product = await unitOfWork.ProductRepository.GetByIdAsync(line.ProductId);
            if (product is null)
                continue;

            if (product.IsSerializedItem())
            {
                product.Stock += line.Quantity;
                product.ModifiedDate = DateTime.UtcNow;
                await unitOfWork.ProductRepository.UpdateAsync(product);

                await deviceLogService.LogDeviceActionAsync(
                    product.Id,
                    DeviceLogAction.RETURNED,
                    referenceId,
                    $"{reason} - {line.Quantity} unit(s) back in stock",
                    null,
                    ct);
            }
            else
            {
                await unitOfWork.ProductStockRepository.AddAsync(new ProductStock
                {
                    ProductId = product.Id,
                    InvoiceNumber = $"RET-{order.Number}",
                    PurchasedDate = DateTime.UtcNow,
                    PurchasedPrice = line.PurchasedPrice,
                    Quantity = line.Quantity,
                    RemainingQuantity = line.Quantity,
                    StoreId = order.StoreId ?? product.StoreId
                }, ct);

                var allBatches = await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(product.Id, ct: ct);
                product.Stock = allBatches.Sum(b => b.RemainingQuantity);
                product.ModifiedDate = DateTime.UtcNow;
                await unitOfWork.ProductRepository.UpdateAsync(product);

                await deviceLogService.LogDeviceActionAsync(
                    product.Id,
                    DeviceLogAction.RETURNED,
                    referenceId,
                    $"{reason} - {line.Quantity} unit(s) back in stock",
                    null,
                    ct);
            }
        }
    }
}
