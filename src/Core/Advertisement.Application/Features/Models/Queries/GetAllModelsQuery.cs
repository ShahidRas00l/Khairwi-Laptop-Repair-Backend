using Advertisement.Application.Features.Models.Dto;
using Advertisement.Application.Models.Common;
using Mediator;
using System.Collections.Generic;

namespace Advertisement.Application.Features.Models.Queries;

public record GetAllModelsQuery() : IRequest<OperationResult<List<ModelDto>>>;
