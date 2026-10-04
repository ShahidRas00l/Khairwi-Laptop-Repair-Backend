using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Brands.Commands.Create;

public record CreateBrandCommand(string Name) : IRequest<OperationResult<bool>>
{
}
public class CreateBrandCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreateBrandCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = new Brand
        {
            Name = request.Name,
            StoreId = identityService.GetStoreId()
        };

        await unitOfWork.BrandRepository.AddAsync(brand);

        return OperationResult<bool>.SuccessResult(true);
    }
}
