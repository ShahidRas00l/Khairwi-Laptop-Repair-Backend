using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class DeviceLog : BaseEntity<int>
{
    public int DeviceId { get; set; } // ProductId
    public DeviceLogAction Action { get; set; }
    public int? ReferenceId { get; set; } // OrderId, TransactionId, ReturnId, Purchase id etc.
    public string? Notes { get; set; }
    public int LoggedBy { get; set; }
    public string LoggedByName { get; set; } = default!;
    public DateTime LoggedAt { get; set; }
    public DateTime? PurchaseDate { get; set; } // When the product was originally purchased

    public Product Device { get; set; } = default!;
    public User.User LoggedByUser { get; set; } = default!;
}