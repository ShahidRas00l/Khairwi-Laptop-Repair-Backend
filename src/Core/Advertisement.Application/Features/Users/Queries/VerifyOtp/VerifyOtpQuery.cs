using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Advertisement.SharedKernel.ValidationBase;
using Advertisement.SharedKernel.ValidationBase.Contracts;
using FluentValidation;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.VerifyOtp;

public record VerifyOtpQuery(string UserKey, string Code) : IRequest<OperationResult<AccessToken>>,
    IValidatableModel<VerifyOtpQuery>
{
    public IValidator<VerifyOtpQuery> ValidateApplicationModel(ApplicationBaseValidationModelProvider<VerifyOtpQuery> validator)
    {
        validator.RuleFor(c => c.Code)
            .NotEmpty()
            .NotNull()
            .Length(6)
            .WithMessage("ParkingOwner code is not valid");

        validator.RuleFor(c => c.UserKey)
            .NotEmpty()
            .NotNull()
            .WithMessage("Invalid user key");

        return validator;
    }
};