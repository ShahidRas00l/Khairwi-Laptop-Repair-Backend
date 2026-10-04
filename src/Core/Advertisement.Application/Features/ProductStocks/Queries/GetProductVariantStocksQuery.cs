using Advertisement.Application.Features.ProductStocks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Queries;

public record GetProductVariantStocksQuery(int ProductId) : IRequest<OperationResult<List<ProductVariantStockDto>>>;
