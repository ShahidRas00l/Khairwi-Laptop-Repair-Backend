using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Update;

public class UpdatePurchaseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdatePurchaseCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdatePurchaseCommand request, CancellationToken cancellationToken)
    {
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.UpdatePurchaseDto.Id);
        if (purchase == null)
            return OperationResult<bool>.FailureResult("Purchase not found");
        var dto = request.UpdatePurchaseDto;
        // Update only allowed fields
        purchase.SellerName = dto.SellerName;
        purchase.DateOfBirth = dto.DateOfBirth;
        purchase.Address = dto.Address;
        purchase.Postcode = dto.Postcode;
        purchase.ContactNumber1 = dto.ContactNumber1;
        purchase.ContactNumber2 = dto.ContactNumber2;
        purchase.ItemMake = dto.ItemMake;
        purchase.ItemModel = dto.ItemModel;
        purchase.ItemColour = dto.ItemColour;
        purchase.ItemNetwork = dto.ItemNetwork;
        purchase.ImeiOrSerial = dto.ImeiOrSerial;
        purchase.Password = dto.Password;
        purchase.ItemDescription = dto.ItemDescription;
        purchase.Time = dto.Time;
        purchase.TransactionDate = dto.TransactionDate;
        purchase.AmountPaid = dto.AmountPaid;
        purchase.ServedBy = dto.ServedBy;
        // Do NOT update SellerIdImage, SellerSignature, BuyerSignature
        await unitOfWork.WalkInPurchaseRepository.UpdateAsync(purchase);
        return OperationResult<bool>.SuccessResult(true);
    }
}
