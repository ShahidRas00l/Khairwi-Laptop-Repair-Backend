using Advertisement.Application.Models.Common;
using Mediator;
using System.ComponentModel.DataAnnotations;

namespace Advertisement.Application.Features.ProductStocks.Commands;

public record AddCasesProductStockVariantDto
{
    [Required]
    public int VariantId { get; set; }
    [Required]
    public int Stock { get; set; }
}

public record AddCasesProductStockCommand : IRequest<OperationResult<bool>>
{
    [Required]
    public string ReferenceNumber { get; set; } = string.Empty;
    [Required]
    public DateTime PurchaseDate { get; set; }
    [Required]
    public decimal PurchasePrice { get; set; }
    [Required]
    public int ProductId { get; set; }
    [Required]
    public List<AddCasesProductStockVariantDto> Variants { get; set; } = [];
}
