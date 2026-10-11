using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.QuickFixes;

public static class QuickFixMapper
{
    public static QuickFixResponse ToResponse(QuickFixRequest entity) => new()
    {
        Id = entity.Id,
        Number = entity.Number,
        CustomerId = entity.CustomerId,
        CustomerName = entity.Customer?.Name,
        CustomerPhone = entity.Customer?.PhoneNumber,
        DeviceType = entity.DeviceType,
        DeviceName = entity.DeviceName,
        Description = entity.Description,
        Address = entity.Address,
        ContactNumber = entity.ContactNumber,
        PreferredDate = entity.PreferredDate,
        Status = entity.Status,
        AssignedTechnicianUserId = entity.AssignedTechnicianUserId,
        AssignedTechnicianName = entity.AssignedTechnicianUser?.FullName,
        AssignedTime = entity.AssignedTime,
        CompletedTime = entity.CompletedTime,
        ResolutionNotes = entity.ResolutionNotes,
        CreatedTime = entity.CreatedTime,
    };
}
