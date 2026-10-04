#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class WalkInPurchase : BaseEntity<int>
{
    public string SellerName { get; set; } = default!;
    public DateTime DateOfBirth { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string Postcode { get; set; } = default!;
    public string ContactNumber1 { get; set; } = default!;
    public string? ContactNumber2 { get; set; } = default!;

    public string ItemMake { get; set; } = default!;
    public string ItemModel { get; set; } = default!;
    public string ItemColour { get; set; } = default!;
    public string ItemNetwork { get; set; } = default!;
    public string ImeiOrSerial { get; set; } = default!;
    public string? Password { get; set; }
    public string? ItemDescription { get; set; }

    public DateTime TransactionDate { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal TotalPaidOutAmount { get; set; }

    public string SellerSignature { get; set; } = default!; // Base64 image string
    public string BuyerSignature { get; set; } = default!;// Base64 image string

    public string ServedBy { get; set; } = default!;
    public string? SellerIdImage { get; set; } // Optional base64 string
    public string Time { get; set; } = default!;
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;
    public DateTime? PaidOutAt { get; set; }
    public string? Description { get; set; }
    public int ProductId { get; set; }
    // Store tracking
    public int? TransferredFromStoreId { get; set; } // The store it was transferred from
    public Store? TransferredFromStore { get; set; } // Navigation property
}

public enum PurchaseStatus
{
    Pending = 0,
    Completed = 1,
    BankTransfered = 2,
    PartiallyCompleted = 3,
}
