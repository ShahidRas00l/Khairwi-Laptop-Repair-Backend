using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Brands.Commands.Update;

public record UpdateBrandCommand(string Name, int Id) : IRequest<OperationResult<bool>>
{
}
public class UpdateBrandCommandHandlerI(IUnitOfWork unitOfWork) : IRequestHandler<UpdateBrandCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.BrandRepository.GetByIdAsync(request.Id);
        if (brand is null)
            return OperationResult<bool>.NotFoundResult("Brand not found");

        brand.Name = request.Name;

        await unitOfWork.BrandRepository.UpdateAsync(brand);

        return OperationResult<bool>.SuccessResult(true);
    }
}
