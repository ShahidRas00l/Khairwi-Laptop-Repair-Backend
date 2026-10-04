using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Queries.Get;

public record GetPurchaseQuery(int Id) : IRequest<OperationResult<PurchaseListResponse>>;
