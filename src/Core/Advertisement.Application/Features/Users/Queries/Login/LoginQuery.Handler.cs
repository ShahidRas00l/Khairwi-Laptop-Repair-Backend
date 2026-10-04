using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Features.Users.Queries.GenerateUserToken;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.Login;

internal class LoginQueryHandler(IJwtService jwtService, IAppUserManager userManager, IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<LoginQuery, OperationResult<AccessToken>>
{
    private readonly IJwtService _jwtService = jwtService;
    private readonly IAppUserManager _userManager = userManager;
    private readonly IMapper _mapper = mapper;

    public async ValueTask<OperationResult<AccessToken>> Handle(LoginQuery request, CancellationToken cancellationToken)
    {

        var user = await _userManager.GetUserByEmail(request.Email);

        if (user is null || user.DeletedTime is not null)
            return OperationResult<AccessToken>.FailureResult($"Account with email {request.Email} not exist");

        var result = await _userManager.AdminLogin(user, request.Password);

        if (!result.Succeeded)
            return OperationResult<AccessToken>.FailureResult("Invalid password");

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateUserAsync(user);

        var token = await _jwtService.GenerateAsync(user);
        token.User = _mapper.Map<UserResponse>(user);

        if (token.User.StoreId > 0)
        {
            var store = await unitOfWork.StoreRepository.GetByIdAsync(token.User.StoreId);
            if (store is not null)
            {
                token.User.StoreName = store.Name;
                token.User.PrinterIp = store.PrinterIp;
                token.User.StoreSimpleAddress = store.Address;
                token.User.VatNumber = store.VatNumber;
                token.User.ReceiptNotes = store.ReceiptNotes;
                // Use a consistent receipt width for 80mm paper (commonly ~42 characters for standard font)
                const int ReceiptWidth = 48;
                token.User.StoreAddress =
                CenterText(store.Name, ReceiptWidth) + "\n" +
                CenterText(store.Address, ReceiptWidth) + "\n" +
                CenterText(store.ContactPersonMobile, ReceiptWidth);

            }
        }

        return OperationResult<AccessToken>.SuccessResult(token);
    }


    private static string CenterText(string text, int width)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var trimmed = text.Trim();
        // Clamp overly long lines to the width to avoid wrap and misalignment
        if (trimmed.Length > width)
        {
            trimmed = trimmed.Substring(0, width);
        }

        int totalPadding = Math.Max(0, width - trimmed.Length);
        int left = totalPadding / 2;
        int right = totalPadding - left;
        return new string(' ', left) + trimmed + new string(' ', right);
    }
}