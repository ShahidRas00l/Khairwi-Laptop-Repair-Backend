#nullable enable
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Products.Commands.Update;

public record UpdateProductCommand(UpdateProductDto UpdateProductDto) : IRequest<OperationResult<bool>>;