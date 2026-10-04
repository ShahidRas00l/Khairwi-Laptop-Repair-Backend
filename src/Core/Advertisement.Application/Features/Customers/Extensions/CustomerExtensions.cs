using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.Customers.Extensions;

public static class CustomerExtensions
{
    public static Customer ToEntity(this CreateCustomerDto dto, int storeId)
    {
        return Customer.Create(
            dto.Name,
            dto.PhoneNumber,
            dto.Email,
            storeId
        );
    }

    public static void UpdateFromDto(this Customer entity, UpdateCustomerDto dto)
    {
        entity.Update(
            dto.Name,
            dto.PhoneNumber,
            dto.Email
        );
    }
}
