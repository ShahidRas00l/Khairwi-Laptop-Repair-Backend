using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Store : BaseEntity<int>
{
    public string Name { get; set; } = default!;

    public string Address { get; set; } = default!;

    public string ContactPersonName { get; set; } = default!;

    public string ContactPersonEmail { get; set; } = default!;

    public string ContactPersonMobile { get; set; } = default!;

    public int Status { get; set; }  // 1 = Active, 2 = Inactive

    public bool ShowDefaultData { get; set; } = true;
    
    public string? PrinterIp { get; set; } = default!;

    public string? VatNumber { get; set; }

    public string? ReceiptNotes { get; set; }

    public string? PurchaseNotes { get; set; }

    public string? ApiKey { get; set; }

    public string? SoftwareHouseId { get; set; }

    public string? ResellerId { get; set; }

    public int? CurrencyId { get; set; }

    public Currency? Currency { get; set; }

    public string? WhatsAppNumber { get; set; }

    public string? StoreHours { get; set; }
}
