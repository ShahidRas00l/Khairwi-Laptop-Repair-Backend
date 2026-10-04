using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Categories.Commands.Create;

public record CreateCategoryCommand(string Name, MainCategory MainCategory, bool IsDefault) : IRequest<OperationResult<bool>>
{
}
public class CreateCategoryCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateCategoryCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Name,
            StoreId = request.IsDefault ? 0 : identityService.GetStoreId(),
            MainCategory = request.MainCategory,
            IsDefault = request.IsDefault,
        };

        if (request.IsDefault)
        {
            var maxSortNumber = await unitOfWork.CategoryRepository.GetMaxDefaultSortNumberAsync();
            category.SortNumber = maxSortNumber + 1;
        }

        await unitOfWork.CategoryRepository.AddAsync(category);

        return OperationResult<bool>.SuccessResult(true);
    }
}
