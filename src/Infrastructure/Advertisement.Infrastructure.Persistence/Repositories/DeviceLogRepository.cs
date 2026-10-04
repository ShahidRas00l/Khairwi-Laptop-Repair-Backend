using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class DeviceLogRepository(ApplicationDbContext db) : IDeviceLogRepository
{
    private readonly ApplicationDbContext _db = db;

    public async Task AddAsync(DeviceLog deviceLog, CancellationToken ct = default)
    {
        await _db.DeviceLogs.AddAsync(deviceLog, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<DeviceLog>> GetByDeviceIdAsync(int deviceId, CancellationToken ct = default)
    {
        return await _db.DeviceLogs
            .Include(d => d.Device)
            .Include(d => d.LoggedByUser)
            .Where(d => d.DeviceId == deviceId)
            .OrderByDescending(d => d.LoggedAt)
            .ToListAsync(ct);
    }

    public async Task<List<DeviceLog>> GetByStoreIdAsync(int storeId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        return await _db.DeviceLogs
            .Include(d => d.Device)
            .Include(d => d.LoggedByUser)
            .Where(d => d.StoreId == storeId)
            .OrderByDescending(d => d.LoggedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResponse<DeviceLog>> GetPagedAsync(DeviceLogPageParameters parameters, CancellationToken ct = default)
    {
        var query = _db.DeviceLogs
            .Include(d => d.Device)
            .Include(d => d.LoggedByUser)
            .AsQueryable();

        if (parameters.DeviceId.HasValue)
            query = query.Where(d => d.DeviceId == parameters.DeviceId.Value);

        if (parameters.StoreId.HasValue && !parameters.DeviceId.HasValue)
            query = query.Where(d => d.StoreId == parameters.StoreId.Value);

        if (parameters.FromDate.HasValue)
            query = query.Where(d => d.LoggedAt >= parameters.FromDate.Value);

        if (parameters.ToDate.HasValue)
            query = query.Where(d => d.LoggedAt <= parameters.ToDate.Value);

        if (!string.IsNullOrEmpty(parameters.Action) && 
            Enum.TryParse<DeviceLogAction>(parameters.Action, out var action))
            query = query.Where(d => d.Action == action);

        // Search functionality across device properties
        if (!string.IsNullOrEmpty(parameters.Search))
        {
            var searchTerm = parameters.Search.ToLower();
            query = query.Where(d => 
                d.Device.Name.ToLower().Contains(searchTerm) ||
                (d.Device.ModelNumber != null && d.Device.ModelNumber.ToLower().Contains(searchTerm)) ||
                (d.Device.InvoiceNumber != null && d.Device.InvoiceNumber.ToLower().Contains(searchTerm)) ||
                (d.Device.Imei1 != null && d.Device.Imei1.ToLower().Contains(searchTerm)) ||
                (d.Device.Imei2 != null && d.Device.Imei2.ToLower().Contains(searchTerm)) ||
                (d.Device.Color != null && d.Device.Color.ToLower().Contains(searchTerm)) ||
                (d.Device.Ram != null && d.Device.Ram.ToLower().Contains(searchTerm)) ||
                (d.Device.StorageCapacity != null && d.Device.StorageCapacity.ToLower().Contains(searchTerm)) ||
                (d.Notes != null && d.Notes.ToLower().Contains(searchTerm)) ||
                d.LoggedByName.ToLower().Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(ct);
        
        var items = await query
            .OrderByDescending(d => d.LoggedAt)
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync(ct);

        return new PaginatedResponse<DeviceLog>(items, totalCount, parameters.PageNumber, parameters.PageSize);
    }
}