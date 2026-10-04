using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.BookRepairs.Dtos;

public record CreateBookRepairDto(
    string Name,
    string Contact,
    string Make,
    string Model,
    string? Imei,
    string DescriptionOfFault,
    string DeviceName,
    decimal AgreedAmount,
    decimal DepositAmount,
    decimal RemainingAmount,
    BookRepairStatus? Status = null);
