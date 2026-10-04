using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Queries;

public record CustomerListQuery(CustomerPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CustomerResponse>>>;
