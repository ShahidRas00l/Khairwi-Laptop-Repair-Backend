using Advertisement.Application.Common;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Features.EndUsers;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Features.PortalCart;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class PortalRepository(ApplicationDbContext dbContext, IMapper mapper) : IPortalRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    // PageParameters bound from a query string defaults PageNumber to 0, which would make Skip() negative
    private static (int PageNumber, int PageSize) Paging(PageParameters p) =>
        (Math.Max(p.PageNumber, 1), p.PageSize > 0 ? p.PageSize : 10);

    public async Task<List<PortalCartItemResponse>> GetCartAsync(int customerId)
    {
        var items = await _dbContext.PortalCartItems
            .AsNoTracking()
            .Include(c => c.Product)
            .ThenInclude(p => p.Brand)
            .Where(c => c.CustomerId == customerId && c.DeletedTime == null && c.Product.DeletedTime == null)
            .OrderBy(c => c.CreatedTime)
            .ToListAsync();

        return items
            .Select(c => new PortalCartItemResponse(
                c.ProductId,
                c.Product.Name,
                c.Product.Image,
                c.Product.Brand?.Name,
                c.Product.ModelNumber,
                c.Product.SellingPrice,
                c.Product.Discount,
                c.Product.Stock,
                c.Quantity))
            .ToList();
    }

    public Task<PortalCartItem?> GetCartItemAsync(int customerId, int productId)
    {
        return _dbContext.PortalCartItems
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.ProductId == productId && c.DeletedTime == null);
    }

    public Task<bool> CartProductExistsAsync(int productId)
    {
        return _dbContext.Products
            .AnyAsync(p => p.Id == productId && p.DeletedTime == null);
    }

    public async Task AddCartItemAsync(PortalCartItem item)
    {
        await _dbContext.PortalCartItems.AddAsync(item);
    }

    public Task UpdateCartItemAsync(PortalCartItem item)
    {
        _dbContext.PortalCartItems.Update(item);
        return Task.CompletedTask;
    }

    public Task RemoveCartItemAsync(PortalCartItem item)
    {
        item.DeletedTime = DateTime.UtcNow;
        _dbContext.PortalCartItems.Update(item);
        return Task.CompletedTask;
    }

    public async Task ClearCartAsync(int customerId)
    {
        var items = await _dbContext.PortalCartItems
            .Where(c => c.CustomerId == customerId && c.DeletedTime == null)
            .ToListAsync();

        foreach (var item in items)
        {
            item.DeletedTime = DateTime.UtcNow;
        }

        _dbContext.PortalCartItems.UpdateRange(items);
    }

    public async Task<PaginatedResponse<OrderListResponse>> GetOrdersByCustomerAsync(int customerId, PageParameters pageParameters)
    {
        var (pageNumber, pageSize) = Paging(pageParameters);
        var query = _dbContext.Orders
            .Include(o => o.Items)
            .AsNoTracking()
            .Where(o => o.DeletedTime == null && o.CustomerId == customerId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.CreatedTime)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<OrderListResponse>(
            mapper.Map<List<OrderListResponse>>(items),
            totalCount,
            pageNumber,
            pageSize);
    }

    public async Task<OrderDetailsResponse?> GetOrderDetailsByNumberAsync(string number, int customerId)
    {
        var order = await _dbContext.Orders
            .Include(o => o.Items)
            .Include(o => o.PlacedBy)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Number == number && o.CustomerId == customerId && o.DeletedTime == null);

        return order is null ? null : mapper.Map<OrderDetailsResponse>(order);
    }

    public async Task<Order?> GetOrderByIdForCustomerAsync(int orderId, int customerId)
    {
        return await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId && o.DeletedTime == null);
    }

    public async Task UpdateOrderAsync(Order order)
    {
        _dbContext.Orders.Update(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<BookRepairResponse>> GetBookRepairsByCustomerAsync(int customerId, PageParameters pageParameters)
    {
        var (pageNumber, pageSize) = Paging(pageParameters);
        var query = _dbContext.BookRepairs
            .AsNoTracking()
            .Where(b => b.DeletedTime == null && b.CustomerId == customerId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(b => b.CreatedTime)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<BookRepairResponse>(
            mapper.Map<List<BookRepairResponse>>(items),
            totalCount,
            pageNumber,
            pageSize);
    }
}

internal class EndUserRepository(ApplicationDbContext dbContext) : IEndUserRepository
{
    private static readonly int[] PortalPermissionIds =
    [
        (int)AppPermission.PortalOrders,
        (int)AppPermission.PortalRepairs,
        (int)AppPermission.PortalQuickFix,
        (int)AppPermission.PortalQueries,
    ];

    public async Task<PaginatedResponse<EndUserResponse>> GetAllAsync(EndUserPageParameters pageParameters)
    {
        var query = dbContext.Users
            .AsNoTracking()
            .Where(u => u.DeletedTime == null
                        && u.UserRoles.Any(ur => ur.Role.Name == "Customer"));

        if (pageParameters.StoreId is > 0)
            query = query.Where(u => u.StoreId == pageParameters.StoreId);

        if (!string.IsNullOrWhiteSpace(pageParameters.Search))
        {
            var s = pageParameters.Search;
            query = query.Where(u => u.FullName.Contains(s) || u.Email!.Contains(s) || u.PhoneNumber!.Contains(s));
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .OrderByDescending(u => u.JoinedAt)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var userIds = users.Select(u => u.Id).ToList();

        var customers = await dbContext.Customers
            .AsNoTracking()
            .Where(c => c.UserId != null && userIds.Contains(c.UserId.Value))
            .ToDictionaryAsync(c => c.UserId!.Value);

        var enabledPerms = await dbContext.UserPermissions
            .AsNoTracking()
            .Where(up => userIds.Contains(up.UserId) && PortalPermissionIds.Contains((int)up.PermissionId))
            .Select(up => new { up.UserId, PermissionId = (int)up.PermissionId })
            .ToListAsync();

        var permissionNames = await dbContext.Permissions
            .AsNoTracking()
            .Where(p => PortalPermissionIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name);

        var items = users.Select(u =>
        {
            customers.TryGetValue(u.Id, out var customer);

            var flags = PortalPermissionIds.Select(pid => new EndUserPermissionFlag(
                pid,
                permissionNames.TryGetValue(pid, out var name) ? name : pid.ToString(),
                enabledPerms.Any(e => e.UserId == u.Id && e.PermissionId == pid)
            )).ToList();

            return new EndUserResponse
            {
                UserId = u.Id,
                CustomerId = customer?.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                PhoneNumber = u.PhoneNumber ?? string.Empty,
                Status = u.Status,
                JoinedAt = u.JoinedAt,
                PortalPermissions = flags,
            };
        }).ToList();

        return new PaginatedResponse<EndUserResponse>(items, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
    }
}
