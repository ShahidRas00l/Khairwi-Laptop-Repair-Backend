using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Queries.GetById;

public record GetSupplierByIdQuery(int Id) : IRequest<OperationResult<SupplierResponse>>;