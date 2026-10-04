namespace Advertisement.Application.Features.Stores.Dtos;

public record UpdateStorePrinterIpDto(string PrinterIp, int? StoreId, string? VatNumber, string? ReceiptNotes, string? PurchaseNotes);
