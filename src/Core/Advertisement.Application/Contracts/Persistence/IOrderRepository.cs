#nullable enable
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IOrderRepository
{
    Task AddAsync(Order invoice);

    Task UpdateAsync(Order invoice);

    Task RemoveItemsAsync(List<OrderItem> items);

    Task UpdateItemsAsync(List<OrderItem> items);
    
    Task<List<OrderItem>> GetItemsAsync(int orderId);
    
    Task<Order?> GetAsync(int orderId);

    Task<Order?> GetByIdAsync(int id);

    Task<Order?> GetByPaymentIntentIdAsync(string paymentIntentId);

    Task<PaginatedResponse<OrderListResponse>> GetAllAsync(OrdersListPageParameters pageParameters);

    Task<OrderDetailsResponse?> GetAsync(string number);

    Task<(int completed, int voided, int cancelled)> GetOrdersStatesAsync();
}