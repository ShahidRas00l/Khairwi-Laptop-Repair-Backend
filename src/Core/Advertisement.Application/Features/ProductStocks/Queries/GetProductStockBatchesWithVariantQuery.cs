using Advertisement.Application.Features.ProductStocks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductStocks.Queries;

public record GetProductStockBatchesWithVariantQuery(int ProductId, int? VariantId = null) : IRequest<OperationResult<List<ProductStockBatchWithVariantDto>>>;
