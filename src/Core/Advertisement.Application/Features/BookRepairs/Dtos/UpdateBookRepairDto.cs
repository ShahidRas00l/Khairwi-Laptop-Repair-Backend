using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.BookRepairs.Dtos;

public record UpdateBookRepairDto(
    int Id,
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
    BookRepairStatus Status);
