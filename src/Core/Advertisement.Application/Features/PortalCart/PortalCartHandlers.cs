using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.PortalCart;

public record PortalCartQuery : IRequest<OperationResult<List<PortalCartItemResponse>>>;

public record SavePortalCartItemCommand(int ProductId, int Quantity) : IRequest<OperationResult<bool>>;

public record RemovePortalCartItemCommand(int ProductId) : IRequest<OperationResult<bool>>;

public record ClearPortalCartCommand : IRequest<OperationResult<bool>>;

public record PortalShopFacetsQuery(int? CategoryId, string? Search) : IRequest<OperationResult<ShopFacetsResponse>>;

public class PortalCartQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalCartQuery, OperationResult<List<PortalCartItemResponse>>>
{
    public async ValueTask<OperationResult<List<PortalCartItemResponse>>> Handle(PortalCartQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<List<PortalCartItemResponse>>.FailureResult("No customer account found for this login");

        var items = await unitOfWork.PortalRepository.GetCartAsync(identity.CustomerId);
        return OperationResult<List<PortalCartItemResponse>>.SuccessResult(items);
    }
}

public class SavePortalCartItemCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<SavePortalCartItemCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SavePortalCartItemCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<bool>.FailureResult("No customer account found for this login");

        if (!identity.Has(AppPermission.PortalOrders))
            return OperationResult<bool>.FailureResult("Ordering is not enabled for your account. Please contact the store.");

        if (request.ProductId <= 0 || request.Quantity < 0)
            return OperationResult<bool>.FailureResult("Invalid product or quantity");

        var existing = await unitOfWork.PortalRepository.GetCartItemAsync(identity.CustomerId, request.ProductId);

        if (request.Quantity == 0)
        {
            if (existing is not null)
            {
                await unitOfWork.PortalRepository.RemoveCartItemAsync(existing);
                await unitOfWork.CommitAsync();
            }
            return OperationResult<bool>.SuccessResult(true);
        }

        if (existing is null)
        {
            var productExists = await unitOfWork.PortalRepository.CartProductExistsAsync(request.ProductId);
            if (!productExists)
                return OperationResult<bool>.NotFoundResult("Product not found");

            await unitOfWork.PortalRepository.AddCartItemAsync(new Domain.Entities.PortalCartItem
            {
                CustomerId = identity.CustomerId,
                StoreId = identity.StoreId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedTime = DateTime.UtcNow,
            });
        }
        else
        {
            existing.Quantity = request.Quantity;
            existing.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.PortalRepository.UpdateCartItemAsync(existing);
        }

        await unitOfWork.CommitAsync();
        return OperationResult<bool>.SuccessResult(true);
    }
}

public class RemovePortalCartItemCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<RemovePortalCartItemCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(RemovePortalCartItemCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<bool>.FailureResult("No customer account found for this login");

        var existing = await unitOfWork.PortalRepository.GetCartItemAsync(identity.CustomerId, request.ProductId);
        if (existing is not null)
        {
            await unitOfWork.PortalRepository.RemoveCartItemAsync(existing);
            await unitOfWork.CommitAsync();
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}

public class ClearPortalCartCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<ClearPortalCartCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(ClearPortalCartCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<bool>.FailureResult("No customer account found for this login");

        await unitOfWork.PortalRepository.ClearCartAsync(identity.CustomerId);
        await unitOfWork.CommitAsync();
        return OperationResult<bool>.SuccessResult(true);
    }
}

public class PortalShopFacetsQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalShopFacetsQuery, OperationResult<ShopFacetsResponse>>
{
    public async ValueTask<OperationResult<ShopFacetsResponse>> Handle(PortalShopFacetsQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<ShopFacetsResponse>.FailureResult("No customer account found for this login");

        var pageParameters = new Features.Products.Dto.ProductsPageParameters
        {
            IsMenu = true,
            StoreId = identity.StoreId,
            CategoryId = request.CategoryId,
            Search = request.Search,
        };

        var products = await unitOfWork.ProductRepository.GetAllAsync(pageParameters);

        var brands = products.Items
            .GroupBy(p => p.BrandId)
            .Select(g => new BrandFacetResponse(g.Key, g.First().BrandName, g.Count()))
            .OrderBy(b => b.BrandName)
            .ToList();

        return OperationResult<ShopFacetsResponse>.SuccessResult(new ShopFacetsResponse(brands));
    }
}
