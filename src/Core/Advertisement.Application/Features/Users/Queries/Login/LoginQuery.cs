using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.GenerateUserToken;

public record LoginQuery(string Email, string Password) : IRequest<OperationResult<AccessToken>>,
    IValidatableModel<LoginQuery>
{
    public IValidator<LoginQuery> ValidateApplicationModel(ApplicationBaseValidationModelProvider<LoginQuery> validator)
    {
        validator.RuleFor(c => c.Password)
            .NotEmpty()
            .NotNull() 
            .WithMessage("Password is not valid");

        validator.RuleFor(c => c.Email)
            .NotEmpty()
            .NotNull()
            .EmailAddress()
            .WithMessage("Invalid Email");

        return validator;
    }
};