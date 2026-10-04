#nullable enable
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.Purchases.Dto;

public record PurchaseListResponse
{
    public int Id { get; set; }
    public string SellerName { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public string ContactNumber1 { get; set; } = string.Empty;
    public string? ContactNumber2 { get; set; }
    public string ItemMake { get; set; } = string.Empty;
    public string ItemModel { get; set; } = string.Empty;
    public string ItemColour { get; set; } = string.Empty;
    public string ItemNetwork { get; set; } = string.Empty;
    public string ImeiOrSerial { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string? ItemDescription { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal TotalPaidOutAmount { get; set; }
    public string SellerSignature { get; set; } = string.Empty;
    public string BuyerSignature { get; set; } = string.Empty;
    public string ServedBy { get; set; } = string.Empty;
    public string? SellerIdImage { get; set; }
    public string Time { get; set; } = string.Empty;
    public PurchaseStatus Status { get; set; }

    public DateTime? PaidOutAt { get; set; }
    public int? TransferredFromStoreId { get; set; }
    public string? TransferredFromStoreName { get; set; }
    public string? StoreName { get; set; }
    public string? StoreAddress { get; set; }
    public int ProductId { get; set; }
}
