using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.BookRepairs.Dtos;

public record BookRepairResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public string DescriptionOfFault { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public decimal AgreedAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public BookRepairStatus Status { get; set; }
    public int? StoreId { get; set; }
}
