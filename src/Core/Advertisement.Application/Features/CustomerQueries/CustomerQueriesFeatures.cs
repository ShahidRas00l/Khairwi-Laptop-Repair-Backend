using Advertisement.Application.Common;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CustomerQueries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.CustomerQueries;

public record CreateCustomerQueryCommand(CreateCustomerQueryDto Dto) : IRequest<OperationResult<CustomerQueryResponse>>;
public record MyCustomerQueriesQuery(PageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CustomerQueryResponse>>>;
public record CustomerQueriesListQuery(CustomerQueryPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CustomerQueryResponse>>>;
public record ReplyCustomerQueryCommand(int Id, string Reply) : IRequest<OperationResult<CustomerQueryResponse>>;

public class CustomerQueryMapper
{
    public static CustomerQueryResponse ToResponse(CustomerQuery entity) => new()
    {
        Id = entity.Id,
        Number = entity.Number,
        CustomerId = entity.CustomerId,
        CustomerName = entity.Customer?.Name,
        Subject = entity.Subject,
        Message = entity.Message,
        Status = entity.Status,
        AdminReply = entity.AdminReply,
        RepliedTime = entity.RepliedTime,
        CreatedTime = entity.CreatedTime,
    };
}

public class CreateCustomerQueryCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomerQueryCommand, OperationResult<CustomerQueryResponse>>
{
    public async ValueTask<OperationResult<CustomerQueryResponse>> Handle(CreateCustomerQueryCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<CustomerQueryResponse>.FailureResult("No customer account found for this login");

        if (!identity.Has(AppPermission.PortalQueries))
            return OperationResult<CustomerQueryResponse>.FailureResult("Queries are not enabled for your account. Please contact the store.");

        if (string.IsNullOrWhiteSpace(request.Dto.Subject) || string.IsNullOrWhiteSpace(request.Dto.Message))
            return OperationResult<CustomerQueryResponse>.FailureResult("Subject and message are required");

        var entity = new CustomerQuery
        {
            Number = $"QRY{DateTime.Now:yyyyMMddHHmmss}{identity.StoreId}",
            CustomerId = identity.CustomerId,
            Subject = request.Dto.Subject,
            Message = request.Dto.Message,
            Status = CustomerQueryStatus.Open,
            StoreId = identity.StoreId,
        };

        await unitOfWork.CustomerQueryRepository.AddAsync(entity);

        var saved = await unitOfWork.CustomerQueryRepository.GetByIdAsync(entity.Id);
        return OperationResult<CustomerQueryResponse>.SuccessResult(CustomerQueryMapper.ToResponse(saved!));
    }
}

public class MyCustomerQueriesQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<MyCustomerQueriesQuery, OperationResult<PaginatedResponse<CustomerQueryResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CustomerQueryResponse>>> Handle(MyCustomerQueriesQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PaginatedResponse<CustomerQueryResponse>>.FailureResult("No customer account found for this login");

        var result = await unitOfWork.CustomerQueryRepository.GetAllAsync(new CustomerQueryPageParameters
        {
            CustomerId = identity.CustomerId,
            PageNumber = request.PageParameters.PageNumber,
            PageSize = request.PageParameters.PageSize,
        });

        return OperationResult<PaginatedResponse<CustomerQueryResponse>>.SuccessResult(result);
    }
}

public class CustomerQueriesListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<CustomerQueriesListQuery, OperationResult<PaginatedResponse<CustomerQueryResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CustomerQueryResponse>>> Handle(CustomerQueriesListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.CustomerQueryRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<CustomerQueryResponse>>.SuccessResult(result);
    }
}

public class ReplyCustomerQueryCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<ReplyCustomerQueryCommand, OperationResult<CustomerQueryResponse>>
{
    public async ValueTask<OperationResult<CustomerQueryResponse>> Handle(ReplyCustomerQueryCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reply))
            return OperationResult<CustomerQueryResponse>.FailureResult("Reply cannot be empty");

        var entity = await unitOfWork.CustomerQueryRepository.GetByIdAsync(request.Id);
        if (entity is null)
            return OperationResult<CustomerQueryResponse>.NotFoundResult("Query not found");

        if (entity.Status == CustomerQueryStatus.Closed)
            return OperationResult<CustomerQueryResponse>.FailureResult("This query is closed");

        entity.Reply(request.Reply);
        await unitOfWork.CustomerQueryRepository.UpdateAsync(entity);

        var saved = await unitOfWork.CustomerQueryRepository.GetByIdAsync(entity.Id);
        return OperationResult<CustomerQueryResponse>.SuccessResult(CustomerQueryMapper.ToResponse(saved!));
    }
}
