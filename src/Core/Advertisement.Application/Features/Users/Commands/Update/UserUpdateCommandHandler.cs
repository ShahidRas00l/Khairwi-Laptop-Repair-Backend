using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.Update;

public class UserUpdateCommandHandler(IUnitOfWork unitOfWork, IFileService fileService)
    : IRequestHandler<UserUpdateCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UserUpdateCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByIdAsync(request.Id);
        if (user == null)
            return OperationResult<bool>.NotFoundResult("User not found.");

        user.FullName = request.FullName;
        user.PhoneNumber = request.PhoneNumber;
        user.Notes = request.Notes;
        user.JoinedAt = request.JoinedAt;
        user.UserName = request.Username;
        
        if (!string.IsNullOrEmpty(request.PinCode))
        {
            user.PinCode = request.PinCode;
        }

        if (request.Image is not null)
        {
            (_, _, user.Image) = await fileService.UploadFileAsync(request.Image, "Users");
        }

        await unitOfWork.UserRepository.UpdateAsync(user);

        await unitOfWork.UserRepository.ReplaceUserRelesAsync(new()
        {
            UserId = user.Id,
            RoleId = request.RoleId,
        }, user.Id);

        return OperationResult<bool>.SuccessResult(true);
    }
}