using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public record CreateBookRepairCommand(CreateBookRepairDto Dto) : IRequest<OperationResult<BookRepairResponse>>;
