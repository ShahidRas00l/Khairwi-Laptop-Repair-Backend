#nullable enable
using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IProductRepository
{
    Task CreateAsync(Product project);
    Task<PaginatedResponse<ProductResponse>> GetAllAsync(ProductsPageParameters pageParameters);
    Task<PaginatedResponse<ProductResponse>> GetSoldDevicesAsync(ProductsPageParameters pageParameters);
    Task UpdateAsync(Product project);
    Task<Product?> GetByIdAsync(int id);
    Task ReduceStockAsync(List<CreateOrderItemDto> items);
    Task<List<string>> GetOutOfStockProductsAsync(List<CreateOrderItemDto> items, int? storeId = null);
    Task<List<Product>> GetProductsAsync(List<int> productIds, int? storeId = null);
    Task<int> GetMaxDefaultSortNumberAsync();
    Task AddRangeAsync(List<Product> products);
}
