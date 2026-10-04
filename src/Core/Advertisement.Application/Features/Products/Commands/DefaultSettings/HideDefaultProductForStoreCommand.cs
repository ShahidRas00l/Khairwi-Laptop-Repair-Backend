using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.DefaultSettings;

public record HideDefaultProductForStoreCommand(int ProductId) : IRequest<OperationResult<bool>>;

public class HideDefaultProductForStoreCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<HideDefaultProductForStoreCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(HideDefaultProductForStoreCommand request, CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId() ?? 0;
        if (storeId == 0)
            return OperationResult<bool>.FailureResult("Only store users can hide default products for their store.");

        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.ProductId);
        if (product is null)
            return OperationResult<bool>.NotFoundResult("Product not found.");

        if (!product.IsDefault)
            return OperationResult<bool>.FailureResult("Only default products can be hidden per store.");

        var setting = await unitOfWork.DefaultProductSettingRepository.GetByStoreAndProductAsync(storeId, request.ProductId);

        if (setting is null)
        {
            setting = new DefaultProductSetting
            {
                StoreId = storeId,
                ProductId = request.ProductId,
                DeletedTime = DateTime.UtcNow,
                DeletedBy = identityService.GetUserId()
            };

            await unitOfWork.DefaultProductSettingRepository.AddAsync(setting);
        }
        else
        {
            setting.DeletedTime = DateTime.UtcNow;
            setting.DeletedBy = identityService.GetUserId();

            await unitOfWork.DefaultProductSettingRepository.UpdateAsync(setting);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
