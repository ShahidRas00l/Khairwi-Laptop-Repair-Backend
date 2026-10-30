using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.Update;

public class UpdateProductCommandHandler(IUnitOfWork unitOfWork, IFileService fileService, IIdentityService identityService)
    : IRequestHandler<UpdateProductCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var request = command.UpdateProductDto;
        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.Id);
        if (product == null)
            return OperationResult<bool>.NotFoundResult("Project not found.");

        if (product.IsDefault && identityService.GetStoreId() != 0)
            return OperationResult<bool>.FailureResult("Default product cannot be updated by store users.");

        var previousStock = product.Stock;

        product.Name = request.Name;
        product.ModelNumber = request.ModelNumber;
        product.Description = request.Description;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;

        product.PurchasedPrice = request.PurchasedPrice;
        product.SellingPrice = request.SellingPrice;
        product.Profit = request.SellingPrice - request.PurchasedPrice;
        product.Status = request.Status;
        product.Stock = request.Stock;
        product.Warranty = request.Warranty;
        product.Color = request.Color;
        product.Imei1 = request.Imei1;
        product.Imei2 = request.Imei2;
        product.Discount = request.Discount;
        product.Ram = request.Ram;
        product.StorageCapacity = request.StorageCapacity;
        product.SupplierId = request.SupplierId;
        product.IsTrending = request.IsTrending;


        if (request.Image is not null)
        {
            (_, _, product.Image) = await fileService.UploadFileAsync(request.Image, "Products");
        }

        if (request.Stock != previousStock)
        {
            product.ModifiedDate = DateTime.UtcNow;
        }

        await unitOfWork.ProductRepository.UpdateAsync(product);

        // Stock edits made through the product form must appear in the Adjustments audit trail
        if (request.Stock != previousStock)
        {
            var adjustment = new StockAdjustment
            {
                ProductId = product.Id,
                Quantity = Math.Abs(request.Stock - previousStock),
                PreviousQuantity = previousStock,
                NewQuantity = request.Stock,
                Type = request.Stock > previousStock ? StockAdjustmentType.Increase : StockAdjustmentType.Decrease,
                Reason = "Stock updated from product edit",
                AdjustedById = identityService.GetUserId(),
                AdjustmentDateTime = DateTime.UtcNow,
                StoreId = product.StoreId,
            };

            await unitOfWork.StockAdjustmentRepository.CreateAsync(adjustment);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
