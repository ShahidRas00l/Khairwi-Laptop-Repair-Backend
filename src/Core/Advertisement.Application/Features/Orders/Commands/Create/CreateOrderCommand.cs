#nullable enable
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Create;

public record CreateOrderItemDto(
    string Name, 
    string? Description, 
    decimal PurchasedPrice, 
    decimal SellPrice, 
    int Quantity, 
    decimal TotalPrice, 
    int Id, 
    int? VariantId = null,
    decimal Discount = 0,
    decimal TotalDiscount = 0);

public record CreateOrderCommand(
    decimal SubTotal,
    decimal Discount,
    decimal DiscountAmount,
    decimal GrandTotal,
    decimal CardAmount,
    decimal CashAmount,
    decimal ChangeDueAmount,
    decimal TenderedAmount,
    string? Notes,
    string PaymentMethod,
    int Status,
    List<CreateOrderItemDto> Items,
    int? CustomerId = null
) : IRequest<OperationResult<OrderDetailsResponse>>
{
}