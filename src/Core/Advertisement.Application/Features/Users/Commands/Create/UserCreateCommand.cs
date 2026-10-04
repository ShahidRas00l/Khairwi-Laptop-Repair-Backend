using Advertisement.Application.Models.Common;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.Users.Commands.Create;

public record UserCreateCommand(
    string FullName,
    string PhoneNumber,
    string Notes,
    int RoleId,
    IFormFile Image,
    string Password,
    string ConfirmPassword,
    string Email,
    string Username,
    DateTime JoinedAt,
    int? StoreId,
    string PinCode
    ) : IRequest<OperationResult<UserCreateCommandResult>>, IValidatableModel<UserCreateCommand>
{

    public IValidator<UserCreateCommand> ValidateApplicationModel(ApplicationBaseValidationModelProvider<UserCreateCommand> validator)
    {
        validator.RuleFor(c => c.Email)
            .NotEmpty()
            .NotNull()
            .WithMessage("Email should not be null")
            .EmailAddress()
            .WithMessage("Email is not valid");

        validator
            .RuleFor(c => c.Password)
            .NotEmpty()
            .NotNull()
            .WithMessage("Password should not be null");

        validator.RuleFor(c => c.ConfirmPassword)
            .NotEmpty()
            .NotNull()
            .WithMessage("Confirm Password should not be null");

        validator
            .RuleFor(c => c.Username)
            .NotEmpty()
            .NotNull()
            .WithMessage("Username should not be null");

        validator
            .RuleFor(c => c.PinCode)
            .NotEmpty()
            .NotNull()
            .WithMessage("Pin Code should not be null");

        return validator;
    }
}