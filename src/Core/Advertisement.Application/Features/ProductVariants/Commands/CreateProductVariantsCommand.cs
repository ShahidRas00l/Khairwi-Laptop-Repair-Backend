using Advertisement.Application.Features.ProductVariants.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ProductVariants.Commands;

public record CreateProductVariantsCommand(int ProductId, List<CreateProductVariantDto> Variants) : IRequest<OperationResult<bool>>;
