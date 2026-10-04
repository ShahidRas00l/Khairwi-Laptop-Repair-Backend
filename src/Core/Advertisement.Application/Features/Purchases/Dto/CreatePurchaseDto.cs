#nullable enable
using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.Purchases.Dto;

public record CreatePurchaseDto(
    string SellerName,
    DateTime DateOfBirth,
    string Address,
    string Postcode,
    string ContactNumber1,
    string? ContactNumber2,
    string ItemMake,
    string ItemModel,
    string ItemColour,
    string ItemNetwork,
    string ImeiOrSerial,
    string? Password,
    string? ItemDescription,
    DateTime TransactionDate,
    decimal AmountPaid,
    string SellerSignature,
    string BuyerSignature,
    string ServedBy,
    string? SellerIdImage,
    string Time
);
