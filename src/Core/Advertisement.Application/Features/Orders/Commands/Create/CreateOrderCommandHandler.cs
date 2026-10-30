#nullable enable
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Create;

public class CreateOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService, IDeviceLogService deviceLogService, IStockManagementService stockManagementService, IDojoPaymentService dojoPaymentService)
: IRequestHandler<CreateOrderCommand, OperationResult<OrderDetailsResponse>>
{
    public async ValueTask<OperationResult<OrderDetailsResponse>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId();

        if (request.Status != 2) // not voided
        {
            var outOfStockList = await unitOfWork.ProductRepository.GetOutOfStockProductsAsync(request.Items, storeId);

            if (outOfStockList.Count is not 0)
            {
                var productNames = string.Join(", ", outOfStockList);
                var message = $"The following products are out of stock: {productNames}";
                return OperationResult<OrderDetailsResponse>.NotFoundResult(message);
            }
        }

        var currentProducts = await unitOfWork.ProductRepository.GetProductsAsync([.. request.Items.Select(i => i.Id)], storeId);

        if (request.Status != 2)
        {
            // Product-level stock checks ignore variants, so validate the exact batch pool before saving
            foreach (var item in request.Items)
            {
                var product = currentProducts.First(p => p.Id == item.Id);
                if (!product.IsNonSerializedItem())
                    continue;

                var batches = item.VariantId.HasValue
                    ? await unitOfWork.ProductStockRepository.GetByProductIdWithVariantAsync(product.Id, item.VariantId, cancellationToken, product.IsDefault ? storeId : null)
                    : await unitOfWork.ProductStockRepository.GetByProductIdAsync(product.Id, cancellationToken, product.IsDefault ? storeId : null);

                var available = batches.Where(b => b.RemainingQuantity > 0).Sum(b => b.RemainingQuantity);
                if (available < item.Quantity)
                    return OperationResult<OrderDetailsResponse>.FailureResult($"{product.Name} has only {available} unit(s) available in stock.");
            }
        }

        var invoice = mapper.Map<Order>(request);
        invoice.Items.ForEach(item =>
        {
            var product = currentProducts.First(p => p.Id == item.ProductId);
            item.ModelNumber = product.ModelNumber;
            item.Color = product.Color;
        });

        invoice.StoreId = storeId;
        invoice.Number = $"POS{DateTime.Now:yyyyMMddHHmmss}{invoice.StoreId}";
        invoice.PlacedById = identityService.GetUserId();
        invoice.CreatedTime = DateTime.UtcNow;
        invoice.ModifiedDate = DateTime.UtcNow;

        invoice.ChangeDueAmount = request.ChangeDueAmount;
        invoice.TenderedAmount = request.TenderedAmount;

        if (invoice.CardAmount > 0 && request.Status != 2)
        {
            var store = storeId != null ? await unitOfWork.StoreRepository.GetByIdAsync(storeId.Value) : null;

            var dojoConfigured = store != null
                && !string.IsNullOrWhiteSpace(store.ApiKey)
                && !string.IsNullOrWhiteSpace(store.SoftwareHouseId)
                && !string.IsNullOrWhiteSpace(store.ResellerId);

            // TODO: once Dojo payment integration testing is complete, make Dojo settings mandatory
            // for card orders again (fail the order instead of silently skipping this block).
            if (dojoConfigured)
            {
                var terminalId = await ResolveTerminalIdAsync(store!, cancellationToken);
                if (string.IsNullOrWhiteSpace(terminalId))
                    return OperationResult<OrderDetailsResponse>.FailureResult("No available or assigned terminal found for this store");

                var paymentIntent = await dojoPaymentService.CreatePaymentIntentAsync(store!.ApiKey!, invoice.CardAmount, "GBP", invoice.Number, cancellationToken);

                invoice.PaymentIntentId = paymentIntent.Id;
                invoice.PaymentIntentStatus = paymentIntent.Status;
                invoice.Status = 4; // Pending

                await dojoPaymentService.CreateTerminalSessionAsync(store.ApiKey!, store.SoftwareHouseId!, store.ResellerId!, terminalId, paymentIntent.Id, cancellationToken);
            }
        }

        await unitOfWork.OrderRepository.AddAsync(invoice);

        if (request.Status != 2)
        {
            // Handle stock reduction and logging for each item
            foreach (var item in request.Items)
            {
                var product = currentProducts.First(p => p.Id == item.Id);

                if (product.IsSerializedItem())
                {
                    // For serialized items: simple stock management (1 or 0)
                    // Just set stock to 0 and log SOLD without purchase date
                    product.Stock -= item.Quantity;
                    await unitOfWork.ProductRepository.UpdateAsync(product);

                    await deviceLogService.LogDeviceActionAsync(
                        item.Id,
                        DeviceLogAction.SOLD,
                        invoice.Id,
                        $"Sold via order {invoice.Number} - Qty: {item.Quantity}",
                        null, // No purchase date needed for serialized items
                        cancellationToken);
                }
                else if (product.IsNonSerializedItem())
                {
                    // For non-serialized items: handle FIFO deduction with variant-specific logic
                    await stockManagementService.ProcessNonSerializedSaleAsync(
                        product,
                        item.Quantity,
                        invoice.Id,
                        invoice.Number,
                        item.VariantId,
                        cancellationToken,
                        product.IsDefault ? storeId : null);
                }
            }
        }

        var order = await unitOfWork.OrderRepository.GetAsync(invoice.Number);

        return OperationResult<OrderDetailsResponse>.SuccessResult(order);
    }

    private async Task<string?> ResolveTerminalIdAsync(Store store, CancellationToken cancellationToken)
    {
        var availableTerminals = await dojoPaymentService.GetAvailableTerminalsAsync(store.ApiKey, store.SoftwareHouseId, store.ResellerId, cancellationToken);
        var firstAvailable = availableTerminals.FirstOrDefault();
        if (firstAvailable != null)
            return firstAvailable.Id;

        var assignedTerminals = await unitOfWork.StoreTerminalRepository.GetByStoreIdAsync(store.Id);
        return assignedTerminals.FirstOrDefault()?.DojoTerminalId;
    }
}