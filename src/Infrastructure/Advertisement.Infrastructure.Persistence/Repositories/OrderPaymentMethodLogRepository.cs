using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class OrderPaymentMethodLogRepository(ApplicationDbContext db) : IOrderPaymentMethodLogRepository
{
    private readonly ApplicationDbContext _db = db;

    public async Task AddAsync(OrderPaymentMethodLog log, CancellationToken ct = default)
    {
        await _db.OrderPaymentMethodLogs.AddAsync(log, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<OrderPaymentMethodLog>> GetByOrderIdAsync(int orderId, CancellationToken ct = default)
    {
        return await _db.OrderPaymentMethodLogs
            .Include(l => l.ChangedByUser)
            .Where(l => l.OrderId == orderId)
            .OrderByDescending(l => l.ChangedAt)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResponse<OrderPaymentMethodLogResponse>> GetAllAsync(OrderPaymentMethodLogPageParameters pageParameters, CancellationToken ct = default)
    {
        var query = _db.OrderPaymentMethodLogs
            .Include(l => l.Order)
            .Include(l => l.ChangedByUser)
            .AsNoTracking()
            .Where(l => l.StoreId == pageParameters.StoreId)
            .OrderByDescending(l => l.ChangedAt)
            .AsQueryable();

        // Date range filtering
        if (pageParameters.FromDate.HasValue)
        {
            query = query.Where(l => l.ChangedAt.Date >= pageParameters.FromDate.Value.Date);
        }

        if (pageParameters.ToDate.HasValue)
        {
            query = query.Where(l => l.ChangedAt.Date <= pageParameters.ToDate.Value.Date);
        }

        // Search filtering
        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            var searchTerm = pageParameters.Search.ToLower();
            query = query.Where(l =>
                l.Order.Number.ToLower().Contains(searchTerm) ||
                l.ChangedByUser.FullName.ToLower().Contains(searchTerm) ||
                l.Reason.ToLower().Contains(searchTerm) ||
                l.PreviousPaymentMethod.ToLower().Contains(searchTerm) ||
                l.NewPaymentMethod.ToLower().Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(ct);

        var logs = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .Select(l => new OrderPaymentMethodLogResponse
            {
                Id = l.Id,
                OrderId = l.OrderId,
                OrderNumber = l.Order.Number,
                PreviousPaymentMethod = l.PreviousPaymentMethod,
                NewPaymentMethod = l.NewPaymentMethod,
                PreviousCardAmount = l.PreviousCardAmount,
                PreviousCashAmount = l.PreviousCashAmount,
                PreviousTenderedAmount = l.PreviousTenderedAmount,
                NewCardAmount = l.NewCardAmount,
                NewCashAmount = l.NewCashAmount,
                NewTenderedAmount = l.NewTenderedAmount,
                ChangedBy = l.ChangedBy,
                ChangedByName = l.ChangedByUser.FullName,
                Reason = l.Reason,
                ChangedAt = l.ChangedAt
            })
            .ToListAsync(ct);

        return new PaginatedResponse<OrderPaymentMethodLogResponse>
        (
            logs,
            totalCount,
            pageParameters.PageNumber,
            pageParameters.PageSize
        );
    }
}