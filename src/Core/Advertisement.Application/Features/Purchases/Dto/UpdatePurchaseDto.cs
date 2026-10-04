using System;

namespace Advertisement.Application.Features.Purchases.Dto;

public class UpdatePurchaseDto
{
    public int Id { get; set; }
    public string SellerName { get; set; } = string.Empty;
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
    public string ServedBy { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
}
