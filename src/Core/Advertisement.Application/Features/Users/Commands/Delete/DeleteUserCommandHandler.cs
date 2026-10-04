using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.Delete;

public class DeleteUserCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<DeleteUserCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByIdAsync(request.UserId);
        if (user == null)
            return OperationResult<bool>.NotFoundResult("User not found.");

        // Assuming your User entity has DeletedBy and DeletedTime for soft delete
        user.DeletedBy = identityService.GetUserId();
        user.DeletedTime = DateTime.UtcNow;

        await unitOfWork.UserRepository.UpdateAsync(user);

        return OperationResult<bool>.SuccessResult(true);
    }
}