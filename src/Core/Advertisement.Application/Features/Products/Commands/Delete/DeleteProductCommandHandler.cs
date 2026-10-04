using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.Delete;

public class DeleteProductCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<DeleteProductCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.Id);
        if (product is null)
            return OperationResult<bool>.NotFoundResult("Product not found.");

        if (product.IsDefault && identityService.GetStoreId() != 0)
            return OperationResult<bool>.FailureResult("Default product cannot be deleted by store users.");

        product.DeletedTime = DateTime.UtcNow;
        product.DeletedBy = identityService.GetUserId();

        await unitOfWork.ProductRepository.UpdateAsync(product);

        return OperationResult<bool>.SuccessResult(true);
    }
}