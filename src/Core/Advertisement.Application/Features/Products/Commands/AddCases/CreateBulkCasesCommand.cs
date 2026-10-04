using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.AddCases;

public record CreateBulkCaseDto
{
    public string Color { get; set; } = string.Empty;
    public int CaseTypeId { get; set; }
    public int CaseSeriesId { get; set; }
    public int BrandId { get; set; }
    public int SupplierId { get; set; }
    public int Stock { get; set; }
    public decimal PurchasedPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string? ModelNumber { get; set; } = default!;
    public int CategoryId { get; set; }
}
public record CreateBulkCasesCommand(List<CreateBulkCaseDto> Cases)
    : IRequest<OperationResult<bool>>;


public class CreateBulkCasesCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityService identityService
) : IRequestHandler<CreateBulkCasesCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(
        CreateBulkCasesCommand request,
        CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId();
        var caseTypes = await unitOfWork.CaseTypeRepository.GetAllAsync(storeId.Value);

        var products = request.Cases.Select(c => new Product
        {
            Color = c.Color,
            CaseTypeId = c.CaseTypeId,
            CaseSeriesId = c.CaseSeriesId,
            ModelNumber = c.ModelNumber,
            BrandId = c.BrandId,
            SupplierId = c.SupplierId,
            Stock = c.Stock,
            PurchasedPrice = c.PurchasedPrice,
            SellingPrice = c.SellingPrice,
            Profit = c.SellingPrice - c.PurchasedPrice,
            StoreId = storeId,
            CreatedTime = DateTime.UtcNow,
            CategoryId = c.CategoryId,
            Name = $"{caseTypes.FirstOrDefault(t => t.Id == c.CaseTypeId)?.Name}",
        }).ToList();

        await unitOfWork.ProductRepository.AddRangeAsync(products);

        return OperationResult<bool>.SuccessResult(true);
    }
}