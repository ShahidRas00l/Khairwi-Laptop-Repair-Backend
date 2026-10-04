using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IOrderPaymentMethodLogRepository
{
    Task AddAsync(OrderPaymentMethodLog log, CancellationToken ct = default);
    Task<List<OrderPaymentMethodLog>> GetByOrderIdAsync(int orderId, CancellationToken ct = default);
    Task<PaginatedResponse<OrderPaymentMethodLogResponse>> GetAllAsync(OrderPaymentMethodLogPageParameters pageParameters, CancellationToken ct = default);
}