using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.EndUsers.Dtos;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Entities.User;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.EndUsers.Commands;

public class CustomerSignUpCommandHandler(IAppUserManager userManager, IUnitOfWork unitOfWork)
    : IRequestHandler<CustomerSignUpCommand, OperationResult<CustomerSignUpResponse>>
{
    private static readonly AppPermission[] DefaultPortalPermissions =
    [
        AppPermission.PortalOrders,
        AppPermission.PortalRepairs,
        AppPermission.PortalQuickFix,
        AppPermission.PortalQueries,
    ];

    public async ValueTask<OperationResult<CustomerSignUpResponse>> Handle(CustomerSignUpCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return OperationResult<CustomerSignUpResponse>.FailureResult("Full name, email, phone number and password are required");
        }

        if (dto.Password != dto.ConfirmPassword)
            return OperationResult<CustomerSignUpResponse>.FailureResult("Password and Confirm Password do not match");

        if (await userManager.GetUserByEmail(dto.Email) is not null)
            return OperationResult<CustomerSignUpResponse>.FailureResult("Email already registered");

        if (await userManager.IsExistUser(dto.PhoneNumber))
            return OperationResult<CustomerSignUpResponse>.FailureResult("Phone number already registered");

        var customerRole = (await unitOfWork.RoleRepository.GetAllAsync())
            .FirstOrDefault(r => r.Name == "Customer");

        if (customerRole is null)
            return OperationResult<CustomerSignUpResponse>.FailureResult("Customer role is not configured on this store");

        var storeId = dto.StoreId ?? 1;

        var user = new User
        {
            FullName = dto.FullName,
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = true,
            PhoneNumber = dto.PhoneNumber,
            PhoneNumberConfirmed = true,
            Status = 1,
            JoinedAt = DateTime.UtcNow,
            StoreId = storeId,
            UserRoles = [new UserRole { RoleId = customerRole.Id }],
        };

        var createResult = await userManager.CreateUserWithPasswordAsync(user, dto.Password);

        if (!createResult.Succeeded)
            return OperationResult<CustomerSignUpResponse>.FailureResult(string.Join(",", createResult.Errors.Select(e => e.Description)));

        var customer = Customer.Create(dto.FullName, dto.PhoneNumber, dto.Email, storeId);
        customer.UserId = user.Id;
        await unitOfWork.CustomerRepository.AddAsync(customer);

        await unitOfWork.UserPermissionRepository.ReplaceAsync(
            user.Id,
            DefaultPortalPermissions.Select(p => (int)p),
            cancellationToken);

        return OperationResult<CustomerSignUpResponse>.SuccessResult(
            new CustomerSignUpResponse(user.Id, customer.Id, user.FullName, user.Email));
    }
}
