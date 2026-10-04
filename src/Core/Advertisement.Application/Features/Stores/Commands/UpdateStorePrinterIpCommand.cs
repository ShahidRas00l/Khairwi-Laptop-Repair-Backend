using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record UpdateStorePrinterIpCommand(int StoreId, string PrinterIp, string? VatNumber, string? ReceiptNotes, string? PurchaseNotes) : IRequest<OperationResult<bool>>;
