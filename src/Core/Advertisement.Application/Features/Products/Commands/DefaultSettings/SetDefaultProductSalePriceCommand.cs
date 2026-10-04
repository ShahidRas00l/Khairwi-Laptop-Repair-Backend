using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.DefaultSettings;

public record SetDefaultProductSalePriceCommand(int ProductId, decimal SalePrice) : IRequest<OperationResult<bool>>;

public class SetDefaultProductSalePriceCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<SetDefaultProductSalePriceCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SetDefaultProductSalePriceCommand request, CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId() ?? 0;
        if (storeId == 0)
            return OperationResult<bool>.FailureResult("Store-specific default product settings can only be set by store users.");

        if (request.SalePrice <= 0)
            return OperationResult<bool>.FailureResult("Sale price must be greater than zero.");

        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.ProductId);
        if (product is null)
            return OperationResult<bool>.NotFoundResult("Product not found.");

        if (!product.IsDefault)
            return OperationResult<bool>.FailureResult("Sale price override can only be set for default products.");

        var setting = await unitOfWork.DefaultProductSettingRepository.GetByStoreAndProductAsync(storeId, request.ProductId);

        if (setting is null)
        {
            setting = new DefaultProductSetting
            {
                StoreId = storeId,
                ProductId = request.ProductId,
                SalePrice = request.SalePrice,
                DeletedTime = null,
                DeletedBy = null
            };

            await unitOfWork.DefaultProductSettingRepository.AddAsync(setting);
        }
        else
        {
            setting.SalePrice = request.SalePrice;
            setting.DeletedTime = null;
            setting.DeletedBy = null;

            await unitOfWork.DefaultProductSettingRepository.UpdateAsync(setting);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
