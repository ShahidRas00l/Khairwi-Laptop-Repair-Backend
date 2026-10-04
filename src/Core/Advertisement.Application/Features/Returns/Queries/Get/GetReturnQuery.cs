using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Returns.Queries.Get;

public record GetReturnQuery(int Id) : IRequest<OperationResult<ReturnDetailsResponse>>;
