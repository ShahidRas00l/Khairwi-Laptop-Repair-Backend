using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.QuickFixes;

public class CreateQuickFixCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateQuickFixCommand, OperationResult<QuickFixResponse>>
{
    public async ValueTask<OperationResult<QuickFixResponse>> Handle(CreateQuickFixCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<QuickFixResponse>.FailureResult("No customer account found for this login");

        if (!identity.Has(AppPermission.PortalQuickFix))
            return OperationResult<QuickFixResponse>.FailureResult("Quick fix requests are not enabled for your account. Please contact the store.");

        var dto = request.Dto;

        if (string.IsNullOrWhiteSpace(dto.DeviceName) ||
            string.IsNullOrWhiteSpace(dto.Description) ||
            string.IsNullOrWhiteSpace(dto.Address) ||
            string.IsNullOrWhiteSpace(dto.ContactNumber))
        {
            return OperationResult<QuickFixResponse>.FailureResult("Device, problem description, address and contact number are required");
        }

        var entity = new QuickFixRequest
        {
            Number = $"QF{DateTime.Now:yyyyMMddHHmmss}{identity.StoreId}",
            CustomerId = identity.CustomerId,
            DeviceType = dto.DeviceType,
            DeviceName = dto.DeviceName,
            Description = dto.Description,
            Address = dto.Address,
            ContactNumber = dto.ContactNumber,
            PreferredDate = dto.PreferredDate,
            Status = QuickFixStatus.Pending,
            StoreId = identity.StoreId,
        };

        await unitOfWork.QuickFixRepository.AddAsync(entity);

        var saved = await unitOfWork.QuickFixRepository.GetByIdAsync(entity.Id);
        return OperationResult<QuickFixResponse>.SuccessResult(QuickFixMapper.ToResponse(saved!));
    }
}

public class MyQuickFixesQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<MyQuickFixesQuery, OperationResult<PaginatedResponse<QuickFixResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<QuickFixResponse>>> Handle(MyQuickFixesQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PaginatedResponse<QuickFixResponse>>.FailureResult("No customer account found for this login");

        var result = await unitOfWork.QuickFixRepository.GetAllAsync(new QuickFixPageParameters
        {
            CustomerId = identity.CustomerId,
            PageNumber = request.PageParameters.PageNumber,
            PageSize = request.PageParameters.PageSize,
        });

        return OperationResult<PaginatedResponse<QuickFixResponse>>.SuccessResult(result);
    }
}

public class CancelQuickFixCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelQuickFixCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CancelQuickFixCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<bool>.FailureResult("No customer account found for this login");

        var entity = await unitOfWork.QuickFixRepository.GetByIdAsync(request.Id);
        if (entity is null || entity.CustomerId != identity.CustomerId)
            return OperationResult<bool>.NotFoundResult("Quick fix request not found");

        if (entity.Status is QuickFixStatus.Completed or QuickFixStatus.Cancelled)
            return OperationResult<bool>.FailureResult("This request can no longer be cancelled");

        entity.Status = QuickFixStatus.Cancelled;
        await unitOfWork.QuickFixRepository.UpdateAsync(entity);

        return OperationResult<bool>.SuccessResult(true);
    }
}

public class QuickFixesListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<QuickFixesListQuery, OperationResult<PaginatedResponse<QuickFixResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<QuickFixResponse>>> Handle(QuickFixesListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.QuickFixRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<QuickFixResponse>>.SuccessResult(result);
    }
}

public class AssignQuickFixCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<AssignQuickFixCommand, OperationResult<QuickFixResponse>>
{
    public async ValueTask<OperationResult<QuickFixResponse>> Handle(AssignQuickFixCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.QuickFixRepository.GetByIdAsync(request.Id);
        if (entity is null)
            return OperationResult<QuickFixResponse>.NotFoundResult("Quick fix request not found");

        if (entity.Status is QuickFixStatus.Completed or QuickFixStatus.Cancelled)
            return OperationResult<QuickFixResponse>.FailureResult("Completed or cancelled requests cannot be assigned");

        var technician = await unitOfWork.UserRepository.GetByIdAsync(request.TechnicianUserId);
        if (technician is null || technician.Status != 1)
            return OperationResult<QuickFixResponse>.FailureResult("Technician not found or inactive");

        entity.Assign(request.TechnicianUserId);
        await unitOfWork.QuickFixRepository.UpdateAsync(entity);

        var saved = await unitOfWork.QuickFixRepository.GetByIdAsync(entity.Id);
        return OperationResult<QuickFixResponse>.SuccessResult(QuickFixMapper.ToResponse(saved!));
    }
}

public class ChangeQuickFixStatusCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeQuickFixStatusCommand, OperationResult<QuickFixResponse>>
{
    public async ValueTask<OperationResult<QuickFixResponse>> Handle(ChangeQuickFixStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.QuickFixRepository.GetByIdAsync(request.Id);
        if (entity is null)
            return OperationResult<QuickFixResponse>.NotFoundResult("Quick fix request not found");

        if (request.Status == QuickFixStatus.Assigned && entity.AssignedTechnicianUserId is null)
            return OperationResult<QuickFixResponse>.FailureResult("Assign a technician before marking the visit as started/assigned");

        if (!string.IsNullOrWhiteSpace(request.ResolutionNotes))
            entity.ResolutionNotes = request.ResolutionNotes;

        entity.ChangeStatus(request.Status);
        await unitOfWork.QuickFixRepository.UpdateAsync(entity);

        var saved = await unitOfWork.QuickFixRepository.GetByIdAsync(entity.Id);
        return OperationResult<QuickFixResponse>.SuccessResult(QuickFixMapper.ToResponse(saved!));
    }
}
