using Advertisement.Application.Common;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Features.EndUsers;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Features.PortalCart;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IPortalRepository
{
    Task<PaginatedResponse<OrderListResponse>> GetOrdersByCustomerAsync(int customerId, PageParameters pageParameters);
    Task<OrderDetailsResponse?> GetOrderDetailsByNumberAsync(string number, int customerId);
    Task<Order?> GetOrderByIdForCustomerAsync(int orderId, int customerId);
    Task UpdateOrderAsync(Order order);
    Task<PaginatedResponse<BookRepairResponse>> GetBookRepairsByCustomerAsync(int customerId, PageParameters pageParameters);
    Task<List<PortalCartItemResponse>> GetCartAsync(int customerId);
    Task<PortalCartItem?> GetCartItemAsync(int customerId, int productId);
    Task<bool> CartProductExistsAsync(int productId);
    Task AddCartItemAsync(PortalCartItem item);
    Task UpdateCartItemAsync(PortalCartItem item);
    Task RemoveCartItemAsync(PortalCartItem item);
    Task ClearCartAsync(int customerId);
}

public interface IEndUserRepository
{
    Task<PaginatedResponse<EndUserResponse>> GetAllAsync(EndUserPageParameters pageParameters);
}
