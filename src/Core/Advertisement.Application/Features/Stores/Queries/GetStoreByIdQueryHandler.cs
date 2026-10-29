using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public class GetStoreByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetStoreByIdQuery, OperationResult<StoreResponse>>
{
    public async ValueTask<OperationResult<StoreResponse>> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.Id);
        if (store == null)
            return OperationResult<StoreResponse>.FailureResult("Store not found");

        Domain.Entities.Currency? currency = null;
        if (store.CurrencyId.HasValue)
            currency = await unitOfWork.CurrencyRepository.GetByIdAsync(store.CurrencyId.Value);

        var response = new StoreResponse
        {
            Id = store.Id,
            Name = store.Name,
            Address = store.Address,
            ContactPersonName = store.ContactPersonName,
            ContactPersonEmail = store.ContactPersonEmail,
            ContactPersonMobile = store.ContactPersonMobile,
            Status = store.Status,
            PrinterIp = store.PrinterIp,
            VatNumber = store.VatNumber,
            ReceiptNotes = store.ReceiptNotes,
            PurchaseNotes = store.PurchaseNotes,
            ApiKey = store.ApiKey,
            SoftwareHouseId = store.SoftwareHouseId,
            ResellerId = store.ResellerId,
            CurrencyId = currency?.Id,
            CurrencyCode = currency?.Code,
            CurrencyName = currency?.Name,
            CurrencySymbol = currency?.Symbol,
            WhatsAppNumber = store.WhatsAppNumber,
            StoreHours = store.StoreHours,
        };
        return OperationResult<StoreResponse>.SuccessResult(response);
    }
}
