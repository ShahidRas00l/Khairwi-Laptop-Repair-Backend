using Advertisement.Application.Features.ProductVariants.Dto;
using Advertisement.Application.Models.Common;
using Mediator;
using System.Collections.Generic;

namespace Advertisement.Application.Features.ProductVariants.Queries;

public record ListProductVariantsQuery(int ProductId) : IRequest<OperationResult<List<ProductVariantDto>>>;
