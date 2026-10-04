using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Brands.Commands.Delete;

public record DeleteBrandCommand(int Id) : IRequest<OperationResult<bool>>
{
}
public class DeleteBrandCommandHandlerI(IUnitOfWork unitOfWork) : IRequestHandler<DeleteBrandCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await unitOfWork.BrandRepository.GetByIdAsync(request.Id);
        if (brand is null)
            return OperationResult<bool>.NotFoundResult("Brand not found");

        await unitOfWork.BrandRepository.DeleteAsync(brand);

        return OperationResult<bool>.SuccessResult(true);
    }
}
