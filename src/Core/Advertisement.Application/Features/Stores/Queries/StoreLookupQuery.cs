using Advertisement.Application.Features.Stores.Dtos;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public record StoreLookupQuery() : IRequest<List<StoreLookupResponse>>;
