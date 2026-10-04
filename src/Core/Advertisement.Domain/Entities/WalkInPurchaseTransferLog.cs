#nullable enable
using Advertisement.Domain.Common;
using UserEntity = Advertisement.Domain.Entities.User.User;

namespace Advertisement.Domain.Entities;

public class WalkInPurchaseTransferLog : BaseEntity<int>
{
    public int WalkInPurchaseId { get; set; }
    public WalkInPurchase WalkInPurchase { get; set; } = default!;

    public int FromStoreId { get; set; }
    public Store FromStore { get; set; } = default!;

    public int ToStoreId { get; set; }
    public Store ToStore { get; set; } = default!;

    public int TransferredBy { get; set; } // UserId from IIdentityService
    public UserEntity TransferredByUser { get; set; } = default!;

    public string? Notes { get; set; }

    // Factory method for creating a transfer log
    public static WalkInPurchaseTransferLog Create(
        int walkInPurchaseId,
        int fromStoreId,
        int toStoreId,
        int transferredBy,
        string? notes = null)
    {
        return new WalkInPurchaseTransferLog
        {
            WalkInPurchaseId = walkInPurchaseId,
            FromStoreId = fromStoreId,
            ToStoreId = toStoreId,
            TransferredBy = transferredBy,
            Notes = notes
        };
    }
}
