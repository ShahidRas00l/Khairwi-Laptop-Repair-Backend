#nullable enable
using Advertisement.Application.Models.Common;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.Users.Commands.Update;

public record UserUpdateCommand(
    int Id,
    string FullName,
    string PhoneNumber,
    string? Notes,
    int RoleId,
    IFormFile? Image,
    string Username,
    DateTime JoinedAt,
    string? PinCode
) : IRequest<OperationResult<bool>>, IValidatableModel<UserUpdateCommand>
{
    public IValidator<UserUpdateCommand> ValidateApplicationModel(ApplicationBaseValidationModelProvider<UserUpdateCommand> validator)
    {
        validator.RuleFor(c => c.FullName)
            .NotEmpty()
            .WithMessage("Full name is required.");

        validator.RuleFor(c => c.Username)
            .NotEmpty()
            .WithMessage("Username is required.");

        validator.RuleFor(c => c.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.");

        validator.RuleFor(c => c.RoleId)
            .GreaterThan(0)
            .WithMessage("Role is required.");

        return validator;
    }
}