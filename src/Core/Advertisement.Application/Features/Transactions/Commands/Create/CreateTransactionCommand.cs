using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Commands.Create;

public record CreateTransactionCommand(TransactionDto Transaction) : IRequest<OperationResult<bool>>
{
}

public class CreateTransactionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService) : IRequestHandler<CreateTransactionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = mapper.Map<Transaction>(request.Transaction);
        transaction.StoreId = identityService.GetStoreId();

        await unitOfWork.TransactionRepository.AddAsync(transaction);

        if (request.Transaction.ProductStocks?.Count > 0)
        {
            var stocks = request.Transaction.ProductStocks.Select(s => mapper.Map<ProductStock>(s)).ToList();
            foreach (var stock in stocks)
            {
                stock.InvoiceNumber = transaction.ReferenceNumber; // Use transaction reference number as invoice number
                stock.StoreId = transaction.StoreId;
                stock.RemainingQuantity = stock.Quantity;
            }
            await unitOfWork.ProductStockRepository.AddRangeAsync(stocks, cancellationToken);
        }

        return OperationResult<bool>.SuccessResult(true);
    }
}
