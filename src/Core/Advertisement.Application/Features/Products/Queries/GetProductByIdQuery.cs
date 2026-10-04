using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Projects.Queries;

public record GetProductByIdQuery(int Id) : IRequest<OperationResult<ProductResponse>>
{
}

public class GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetProductByIdQuery, OperationResult<ProductResponse>>
{
    public async ValueTask<OperationResult<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.GetByIdAsync(request.Id);
        if (product is null)
            return OperationResult<ProductResponse>.NotFoundResult("Product not found.");

        var result = mapper.Map<ProductResponse>(product);

        return OperationResult<ProductResponse>.SuccessResult(result);
    }
}
