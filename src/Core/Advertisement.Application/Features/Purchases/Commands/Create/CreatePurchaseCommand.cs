using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace Advertisement.Application.Features.Purchases.Commands.Create;

public record CreatePurchaseCommand(CreatePurchaseDto CreatePurchaseDto) : IRequest<OperationResult<PurchaseListResponse>>
{
}

public class CreatePurchaseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService, IIdentityService identityService) : IRequestHandler<CreatePurchaseCommand, OperationResult<PurchaseListResponse>>
{
    public async ValueTask<OperationResult<PurchaseListResponse>> Handle(CreatePurchaseCommand request, CancellationToken cancellationToken)
    {
        var purchase = mapper.Map<WalkInPurchase>(request.CreatePurchaseDto);
        purchase.StoreId = identityService.GetStoreId();

        if (request.CreatePurchaseDto.SellerIdImage is not null)
        {
            var image = Base64ToFormFile(request.CreatePurchaseDto.SellerIdImage, request.CreatePurchaseDto.SellerName);
            (_, _, purchase.SellerIdImage) = await fileService.UploadFileAsync(image, "Purchases");
        }

        await unitOfWork.WalkInPurchaseRepository.CreateAsync(purchase);

        var response = mapper.Map<PurchaseListResponse>(purchase);

        return OperationResult<PurchaseListResponse>.SuccessResult(response);
    }

    public static IFormFile Base64ToFormFile(string base64, string fileNameWithoutExtension)
    {
        // Extract MIME type (e.g. "image/png")
        var match = Regex.Match(base64, @"^data:(?<type>image\/[a-zA-Z]+);base64,");
        var mimeType = match.Success ? match.Groups["type"].Value : "image/png";

        // Map MIME type to extension
        var extension = mimeType switch
        {
            "image/jpeg" => ".jpg",
            "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            _ => ".png"
        };

        // Remove base64 prefix
        var base64Data = Regex.Replace(base64, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);
        var bytes = Convert.FromBase64String(base64Data);
        var stream = new MemoryStream(bytes);

        // Append extension to filename
        var fileName = $"{fileNameWithoutExtension}{extension}";

        return new FormFile(stream, 0, bytes.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = mimeType
        };
    }

}
