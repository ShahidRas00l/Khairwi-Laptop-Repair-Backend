#nullable enable
using Advertisement.Application.Models.Common;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.Suppliers.Commands.Create;

public record CreateSupplierCommand(
    string Name,
    string? Notes,
    IFormFile? Image,
    string ContactPersonName,
    string ContactPersonEmail,
    string ContactPersonMobile,
    int? SortNumber = null
) : IRequest<OperationResult<bool>>, IValidatableModel<CreateSupplierCommand>
{
    public IValidator<CreateSupplierCommand> ValidateApplicationModel(ApplicationBaseValidationModelProvider<CreateSupplierCommand> validator)
    {
        validator.RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Client name is required.");

        validator.RuleFor(c => c.ContactPersonName)
            .NotEmpty()
            .WithMessage("Contact person name is required.");

        validator.RuleFor(c => c.ContactPersonEmail)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("A valid email is required.");

        validator.RuleFor(c => c.ContactPersonMobile)
            .NotEmpty()
            .WithMessage("Contact person mobile is required.");

        return validator;
    }
}