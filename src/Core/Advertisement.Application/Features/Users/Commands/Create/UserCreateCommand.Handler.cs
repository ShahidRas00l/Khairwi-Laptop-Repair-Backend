using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities.User;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.Create;

internal class UserCreateCommandHandler(IAppUserManager userRepository, IFileService fileService, IIdentityService identityService) : IRequestHandler<UserCreateCommand, OperationResult<UserCreateCommandResult>>
{

    private readonly IAppUserManager _userManager = userRepository;

    public async ValueTask<OperationResult<UserCreateCommandResult>> Handle(UserCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.Password != request.ConfirmPassword)
            return OperationResult<UserCreateCommandResult>.FailureResult("Password and Confirm Password does not match");

        var emailExist = await _userManager.GetUserByEmail(request.Email);

        if (emailExist != null)
            return OperationResult<UserCreateCommandResult>.FailureResult("Email already exists");

        var storeId = request.StoreId ?? identityService.GetStoreId();

        var user = new User
        {
            PhoneNumber = request.PhoneNumber,
            UserName = request.Username,
            Email = request.Email,
            EmailConfirmed = true,
            JoinedAt = request.JoinedAt,
            FullName = request.FullName,
            Notes = request.Notes,
            PinCode = request.PinCode,
            Status = 1,
            UserRoles = [new() { RoleId = request.RoleId }],
            StoreId = storeId,
        };

        if (request.Image is not null)
        {
            (_, _, user.Image) = await fileService.UploadFileAsync(request.Image, "Users");
        }

        var createResult = await _userManager.CreateUserWithPasswordAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            return OperationResult<UserCreateCommandResult>.FailureResult(string.Join(",", createResult.Errors.Select(c => c.Description)));
        }

        return OperationResult<UserCreateCommandResult>.SuccessResult(new UserCreateCommandResult { UserGeneratedKey = user.GeneratedCode });
    }
}