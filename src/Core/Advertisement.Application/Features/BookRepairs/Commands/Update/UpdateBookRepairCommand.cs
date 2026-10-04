using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public record UpdateBookRepairCommand(UpdateBookRepairDto Dto) : IRequest<OperationResult<bool>>;
