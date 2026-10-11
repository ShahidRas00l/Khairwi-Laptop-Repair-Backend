using Advertisement.Application.Common;
using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.QuickFixes;

// Portal (end user)
public record CreateQuickFixCommand(CreateQuickFixDto Dto) : IRequest<OperationResult<QuickFixResponse>>;
public record MyQuickFixesQuery(PageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<QuickFixResponse>>>;
public record CancelQuickFixCommand(int Id) : IRequest<OperationResult<bool>>;

// Admin
public record AssignQuickFixCommand(int Id, int TechnicianUserId) : IRequest<OperationResult<QuickFixResponse>>;
public record ChangeQuickFixStatusCommand(int Id, QuickFixStatus Status, string? ResolutionNotes) : IRequest<OperationResult<QuickFixResponse>>;
public record QuickFixesListQuery(QuickFixPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<QuickFixResponse>>>;
