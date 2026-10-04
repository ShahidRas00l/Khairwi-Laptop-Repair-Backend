using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.GenerateUserToken;

public record LoginByPinCodeQuery(string PinCode) : IRequest<OperationResult<AccessToken>>,
    IValidatableModel<LoginByPinCodeQuery>
{
    public IValidator<LoginByPinCodeQuery> ValidateApplicationModel(ApplicationBaseValidationModelProvider<LoginByPinCodeQuery> validator)
    {
        validator.RuleFor(c => c.PinCode)
            .NotEmpty()
            .NotNull()
            .WithMessage("Pin code is not valid");

        return validator;
    }
};
