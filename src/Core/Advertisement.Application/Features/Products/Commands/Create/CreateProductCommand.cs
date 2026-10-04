using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Extensions;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.Create;

public record CreateProductCommand(CreateProductDto ProductDto) : IRequest<OperationResult<bool>>
{
}

public class CreateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService, IIdentityService identityService, IDeviceLogService deviceLogService) : IRequestHandler<CreateProductCommand, OperationResult<bool>>
{

    public async ValueTask<OperationResult<bool>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = mapper.Map<Product>(request.ProductDto);
        product.Profit = (request.ProductDto.SellingPrice - request.ProductDto.PurchasedPrice);
        product.StoreId = request.ProductDto.IsDefault ? 0 : identityService.GetStoreId();

        if (request.ProductDto.IsDefault)
        {
            var maxSortNumber = await unitOfWork.ProductRepository.GetMaxDefaultSortNumberAsync();
            product.SortNumber = maxSortNumber + 1;
        }

        if (request.ProductDto.Image is not null)
        {
            (_, _, product.Image) = await fileService.UploadFileAsync(request.ProductDto.Image, "Products");
        }


        await unitOfWork.ProductRepository.CreateAsync(product);

        product = await unitOfWork.ProductRepository.GetByIdAsync(product.Id);
        if (product == null)
        {
            return OperationResult<bool>.FailureResult("Product was created but could not be reloaded.");
        }

        // Only log device addition for serialized items (Mobile, Laptop, Tablet)
        // Non-serialized items (Accessories, Case, Others) should not be logged when added
        if (product.IsSerializedItem())
        {
            await deviceLogService.LogDeviceActionAsync(
                product.Id,
                DeviceLogAction.ADDED,
                null,
                $"Product added: {product.Name}",
                DateTime.UtcNow, // Purchase date is when the product was added
                cancellationToken);
        }
        else 
        {
            // Create product stock entry for non-serialized items
            var storeId = identityService.GetStoreId();
            var previousQuantity = (await unitOfWork.ProductStockRepository.GetByProductIdAsync(product.Id, cancellationToken, storeId))
                .Sum(stock => stock.RemainingQuantity);

            var productStock = new ProductStock
            {
                ProductId = product.Id,
                VariantId = null,
                InvoiceNumber = request.ProductDto.InvoiceNumber ?? "N/A",
                PurchasedDate = DateTime.UtcNow,
                PurchasedPrice = request.ProductDto.PurchasedPrice,
                Quantity = request.ProductDto.Stock,
                RemainingQuantity = request.ProductDto.Stock,
                StoreId = request.ProductDto.IsDefault ? 0 : storeId
            };

            await unitOfWork.ProductStockRepository.AddAsync(productStock, cancellationToken);

            var stockAdjustment = new StockAdjustment
            {
                ProductId = product.Id,
                ProductStockId = productStock.Id,
                TargetPurchaseDate = productStock.PurchasedDate,
                Quantity = productStock.Quantity,
                PreviousQuantity = previousQuantity,
                NewQuantity = previousQuantity + productStock.Quantity,
                Type = StockAdjustmentType.Increase,
                Reason = $"Auto batch created during product creation{(string.IsNullOrWhiteSpace(request.ProductDto.InvoiceNumber) ? string.Empty : $" for invoice '{request.ProductDto.InvoiceNumber}'")}",
                AdjustedById = identityService.GetUserId(),
                AdjustmentDateTime = DateTime.UtcNow,
                StoreId = productStock.StoreId
            };

            product.Stock = stockAdjustment.NewQuantity;
            product.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.ProductRepository.UpdateAsync(product);
            await unitOfWork.StockAdjustmentRepository.CreateAsync(stockAdjustment);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
