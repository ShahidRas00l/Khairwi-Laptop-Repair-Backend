using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Categories.Commands.Update;

public record UpdateCategoryCommand(string Name, int Id, MainCategory MainCategory) : IRequest<OperationResult<bool>>
{
}
public class UpdateCategoryCommandHandlerI(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<UpdateCategoryCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.CategoryRepository.GetByIdAsync(request.Id);
        if (brand is null)
            return OperationResult<bool>.NotFoundResult("Category not found");

        if (brand.IsDefault && identityService.GetStoreId() != 0)
            return OperationResult<bool>.FailureResult("Default category cannot be updated by store users.");

        brand.Name = request.Name;
        brand.MainCategory = request.MainCategory; 

        await unitOfWork.CategoryRepository.UpdateAsync(brand);

        return OperationResult<bool>.SuccessResult(true);
    }
}
