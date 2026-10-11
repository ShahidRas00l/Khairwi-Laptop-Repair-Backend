using Advertisement.Application.Common;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.PortalRepairs;

public class CreatePortalRepairCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePortalRepairCommand, OperationResult<BookRepairResponse>>
{
    public async ValueTask<OperationResult<BookRepairResponse>> Handle(CreatePortalRepairCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<BookRepairResponse>.FailureResult("No customer account found for this login");

        if (!identity.Has(AppPermission.PortalRepairs))
            return OperationResult<BookRepairResponse>.FailureResult("Repair booking is not enabled for your account. Please contact the store.");

        var dto = request.Dto;

        if (string.IsNullOrWhiteSpace(dto.Name) ||
            string.IsNullOrWhiteSpace(dto.Contact) ||
            string.IsNullOrWhiteSpace(dto.DeviceName) ||
            string.IsNullOrWhiteSpace(dto.DescriptionOfFault))
        {
            return OperationResult<BookRepairResponse>.FailureResult("Name, contact, device and fault description are required");
        }

        var entity = new BookRepair
        {
            Name = dto.Name,
            Contact = dto.Contact,
            Make = dto.Make,
            Model = dto.Model,
            Imei = dto.Imei,
            DescriptionOfFault = dto.DescriptionOfFault,
            DeviceName = dto.DeviceName,
            AgreedAmount = dto.AgreedAmount,
            DepositAmount = dto.DepositAmount,
            RemainingAmount = dto.RemainingAmount,
            Status = BookRepairStatus.Pending,
            StoreId = identity.StoreId,
            CustomerId = identity.CustomerId,
            Number = $"BR{DateTime.Now:yyyyMMddHHmmss}{identity.StoreId}",
        };

        await unitOfWork.BookRepairRepository.AddAsync(entity);

        return OperationResult<BookRepairResponse>.SuccessResult(ToResponse(entity));
    }

    internal static BookRepairResponse ToResponse(BookRepair entity) => new()
    {
        Id = entity.Id,
        Number = entity.Number,
        Name = entity.Name,
        Contact = entity.Contact,
        Make = entity.Make,
        Model = entity.Model,
        Imei = entity.Imei,
        DescriptionOfFault = entity.DescriptionOfFault,
        DeviceName = entity.DeviceName,
        AgreedAmount = entity.AgreedAmount,
        DepositAmount = entity.DepositAmount,
        RemainingAmount = entity.RemainingAmount,
        Status = entity.Status,
        StoreId = entity.StoreId,
    };
}

public class PortalRepairsListQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalRepairsListQuery, OperationResult<PaginatedResponse<BookRepairResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<BookRepairResponse>>> Handle(PortalRepairsListQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PaginatedResponse<BookRepairResponse>>.FailureResult("No customer account found for this login");

        var items = await unitOfWork.PortalRepository.GetBookRepairsByCustomerAsync(identity.CustomerId, request.PageParameters);
        return OperationResult<PaginatedResponse<BookRepairResponse>>.SuccessResult(items);
    }
}
