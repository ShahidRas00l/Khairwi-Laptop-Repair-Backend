namespace Advertisement.Application.Features.Stores.Dtos;

public record StoreResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string ContactPersonEmail { get; set; } = string.Empty;
    public string ContactPersonMobile { get; set; } = string.Empty;
    public int Status { get; set; }
    public bool ShowDefaultData { get; set; }
    public string? PrinterIp { get; set; }
    public string? VatNumber { get; set; }
    public string? ReceiptNotes { get; set; }
    public string? PurchaseNotes { get; set; }
    public string? ApiKey { get; set; }
    public string? SoftwareHouseId { get; set; }
    public string? ResellerId { get; set; }
    public int? CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencySymbol { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? StoreHours { get; set; }
}
