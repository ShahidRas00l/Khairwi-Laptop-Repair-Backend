using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.GetDetails;

public class GetTransactionDetailsQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetTransactionDetailsQuery, OperationResult<TransactionDetailsResponse>>
{
    public async ValueTask<OperationResult<TransactionDetailsResponse>> Handle(GetTransactionDetailsQuery request, CancellationToken cancellationToken)
    {
        var entity = await uow.TransactionRepository.GetDetailsByIdAsync(request.Id);
        if (entity is null)
            return OperationResult<TransactionDetailsResponse>.NotFoundResult("Transaction not found.");

        var dto = mapper.Map<TransactionDetailsResponse>(entity);
        
        // Get product stocks by transaction reference number (which maps to invoice number)
        if (!string.IsNullOrEmpty(entity.ReferenceNumber))
        {
            var productStocks = await uow.ProductStockRepository.GetByInvoiceNumberAsync(entity.ReferenceNumber, cancellationToken);
            dto.ProductStocks = productStocks?.Select(mapper.Map<ProductStockItemResponse>).ToList() ?? [];
        }
        else
        {
            dto.ProductStocks = [];
        }
        
        return OperationResult<TransactionDetailsResponse>.SuccessResult(dto);
    }
}
