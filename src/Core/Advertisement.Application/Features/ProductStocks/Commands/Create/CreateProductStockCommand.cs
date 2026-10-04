using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Commands.Create;

public record CreateProductStockCommand : IRequest<OperationResult<bool>>
{
    public ProductStockDto ProductStock { get; set; } = default!;
    public string ReferenceNumber { get; set; } = default!; // Invoice Number
}