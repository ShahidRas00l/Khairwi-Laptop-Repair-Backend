using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Categories.Commands.Delete;

public record DeleteCategoryCommand(int Id) : IRequest<OperationResult<bool>>
{
}
public class DeleteCategoryCommandHandlerI(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<DeleteCategoryCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.CategoryRepository.GetByIdAsync(request.Id);
        if (brand is null)
            return OperationResult<bool>.NotFoundResult("Category not found");

        if (brand.IsDefault && identityService.GetStoreId() != 0)
            return OperationResult<bool>.FailureResult("Default category cannot be deleted by store users.");

        await unitOfWork.CategoryRepository.DeleteAsync(brand);

        return OperationResult<bool>.SuccessResult(true);
    }
}
