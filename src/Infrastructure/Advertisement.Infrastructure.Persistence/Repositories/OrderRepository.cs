#nullable enable
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class OrderRepository(ApplicationDbContext dbContext, IMapper mapper) : IOrderRepository
{
    public async Task AddAsync(Order invoice)
    {
        await dbContext.Orders.AddAsync(invoice);

        await dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<OrderListResponse>> GetAllAsync(OrdersListPageParameters pageParameters)
    {
        var query = dbContext.Orders
            .Include(o => o.Items)
            .Include(i => i.PlacedBy)
            .AsNoTracking()
            .Where(i => i.DeletedTime == null && i.StoreId == pageParameters.StoreId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(i => i.PlacedBy.FullName.Contains(pageParameters.Search) || i.Number.Contains(pageParameters.Search));
        }

        if (pageParameters.FromDate.HasValue)
        {
            query = query.Where(o => o.CreatedTime >= pageParameters.FromDate.Value);
        }

        if (pageParameters.ToDate.HasValue)
        {
            query = query.Where(o => o.CreatedTime <= pageParameters.ToDate.Value);
        }

        else
        {
            var last7Days = DateTime.UtcNow.AddDays(-7);

            query = query.Where(o => o.CreatedTime >= last7Days);
        }

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(i => i.Status == pageParameters.Status.Value);
        }

        var totalCount = await query.CountAsync();

        var invoices = await query
            .OrderByDescending(i => i.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var mappedResponse = mapper.Map<List<OrderListResponse>>(invoices);

        return new PaginatedResponse<OrderListResponse>
        (
          mappedResponse,
          totalCount,
          pageParameters.PageNumber,
          pageParameters.PageSize
        );

    }

    public async Task<OrderDetailsResponse?> GetAsync(string number)
    {
        var response = await dbContext.Orders
            .Include(i => i.Items)
            .Include(i => i.PlacedBy)
            .AsNoTracking()
            .FirstOrDefaultAsync(inv => inv.Number.Equals(number) && inv.DeletedTime == null);

        if (response is null)
            return null!;

        var returns = await dbContext.Returns.Where(r => r.OrderId == response.Id && r.DeletedTime == null).SumAsync(r => r.TotalRefundAmount);

        var result = mapper.Map<OrderDetailsResponse>(response);

        var productIds = response.Items.Select(i => i.ProductId).Distinct().ToList();
        var productDetails = await dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .Include(p => p.Category)
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Id, p => new
            {
                p.Category.MainCategory,
                p.Imei1,
                p.Imei2,
                p.Ram,
                p.StorageCapacity
            });

        foreach (var item in result.Items)
        {
            if (productDetails.TryGetValue(item.ProductId, out var product))
            {
                item.MainCategory = product.MainCategory;
                item.Imei1 = product.Imei1;
                item.Imei2 = product.Imei2;
                item.Ram = product.Ram;
                item.StorageCapacity = product.StorageCapacity;
            }
        }

        result.Refunded = returns;

        return result;
    }

    public async Task<Order?> GetAsync(int orderId)
    {
        return await dbContext.Orders
            .FirstOrDefaultAsync(inv => inv.Id == orderId && inv.DeletedTime == null);
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await dbContext.Orders
            .Include(i => i.Items)
            .FirstOrDefaultAsync(inv => inv.Id == id && inv.DeletedTime == null);
    }

    public async Task<Order?> GetByPaymentIntentIdAsync(string paymentIntentId)
    {
        return await dbContext.Orders
            .FirstOrDefaultAsync(inv => inv.PaymentIntentId == paymentIntentId && inv.DeletedTime == null);
    }

    public async Task<List<OrderItem>> GetItemsAsync(int orderId)
    {
        var items = await dbContext.OrderItems.Where(it => it.InvoiceId == orderId).ToListAsync();

        return items;
    }

    public async Task<(int completed, int voided, int cancelled)> GetOrdersStatesAsync()
    {
        var completed = await dbContext.Orders.Where(inv => inv.DeletedTime == null).CountAsync(c => c.Status == 1);
        var voided = await dbContext.Orders.Where(inv => inv.DeletedTime == null).CountAsync(c => c.Status == 2);
        var cancelled = await dbContext.Orders.Where(inv => inv.DeletedTime == null).CountAsync(c => c.Status == 3);

        return (completed, voided, cancelled);
    }

    public Task RemoveItemsAsync(List<OrderItem> items)
    {
        dbContext.OrderItems.RemoveRange(items);
        return dbContext.SaveChangesAsync();
    }

    public Task UpdateItemsAsync(List<OrderItem> items)
    {
        dbContext.OrderItems.UpdateRange(items);
        return dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order invoice)
    {
        dbContext.Orders.Update(invoice);

        await dbContext.SaveChangesAsync();
    }
}