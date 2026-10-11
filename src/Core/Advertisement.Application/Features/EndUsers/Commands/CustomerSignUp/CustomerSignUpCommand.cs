using Advertisement.Application.Features.EndUsers.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.EndUsers.Commands;

public record CustomerSignUpDto(
    string FullName,
    string Email,
    string PhoneNumber,
    string Password,
    string ConfirmPassword,
    int? StoreId);

public record CustomerSignUpCommand(CustomerSignUpDto Dto) : IRequest<OperationResult<CustomerSignUpResponse>>;
