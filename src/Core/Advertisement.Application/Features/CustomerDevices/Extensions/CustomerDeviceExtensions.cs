using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.CustomerDevices.Extensions;

public static class CustomerDeviceExtensions
{
    public static CustomerDevice ToEntity(this CreateCustomerDeviceDto dto, int storeId, string number)
    {
        return CustomerDevice.Create(
            number,
            dto.Name,
            dto.Model,
            dto.Imei,
            dto.Priority,
            dto.Status,
            dto.IssueDescription,
            dto.EstimatedCompletionDate,
            dto.LabCost,
            dto.QuotedPrice,
            dto.Discount,
            dto.DeviceType,
            dto.CustomerId,
            storeId
        );
    }

    public static void UpdateFromDto(this CustomerDevice entity, UpdateCustomerDeviceDto dto)
    {
        entity.Update(
            dto.Name,
            dto.Model,
            dto.Imei,
            dto.Priority,
            dto.Status,
            dto.IssueDescription,
            dto.EstimatedCompletionDate,
            dto.LabCost,
            dto.QuotedPrice,
            dto.Discount,
            dto.DeviceType,
            dto.CustomerId
        );
    }
}
