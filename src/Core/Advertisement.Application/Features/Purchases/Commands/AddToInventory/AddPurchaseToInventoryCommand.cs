using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.AddToInventory;

public record AddPurchaseToInventoryCommand(AddPurchaseToInventoryDto Dto) : IRequest<OperationResult<bool>>
{
}

public class AddPurchaseToInventoryCommandHandler(IUnitOfWork unitOfWork, IDeviceLogService deviceLogService) : IRequestHandler<AddPurchaseToInventoryCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(AddPurchaseToInventoryCommand request, CancellationToken cancellationToken)
    {
        // Get the purchase
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.Dto.PurchaseId);
        if (purchase == null)
            return OperationResult<bool>.NotFoundResult("Purchase not found.");

        // Check if product already exists for this purchase
        if (purchase.ProductId != 0)
            return OperationResult<bool>.FailureResult("Product already exists for this purchase.");

        // Get a category with MainCategory = Mobile
        var storeId = purchase.StoreId ?? 0;
        var categories = await unitOfWork.CategoryRepository.GetAllAsync(storeId);
        var deviceCategory = categories.FirstOrDefault(c => c.MainCategory == MainCategory.DeviceSale) ?? categories.FirstOrDefault(c => c.MainCategory == MainCategory.Mobile);
        if (deviceCategory == null)
            return OperationResult<bool>.FailureResult("Mobile category not found for this store.");

        // Create the product from purchase data
        var product = new Product
        {
            Name = $"{purchase.ItemMake} {purchase.ItemModel}",
            ModelNumber = purchase.ItemModel,
            PurchasedPrice = purchase.AmountPaid,
            SellingPrice = request.Dto.SalePrice,
            Stock = 1,
            Status = 1, // Active
            Imei1 = purchase.ImeiOrSerial,
            Color = purchase.ItemColour,
            CategoryId = deviceCategory.Id,
            BrandId = request.Dto.BrandId ?? null,
            StoreId = storeId
        };

        await unitOfWork.ProductRepository.CreateAsync(product);

        // Update the purchase with the product ID
        purchase.ProductId = product.Id;
        await unitOfWork.WalkInPurchaseRepository.UpdateAsync(purchase);

        await deviceLogService.LogDeviceActionAsync(
              product.Id,
              DeviceLogAction.ADDED,
              purchase.Id,
              $"Device added from purchase: {product.Name}",
              DateTime.UtcNow, // Purchase date is when the product was added
              cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }
}
