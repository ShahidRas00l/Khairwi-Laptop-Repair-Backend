#nullable enable
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Returns.Commands.Create;

public record CreateReturnItemDto(int OrderItemId, int Quantity, decimal RefundAmount, string? Reason);

public record CreateReturnCommand(
    int OrderId,
    string? Notes,
    decimal CashRefundAmount,
    decimal CardRefundAmount,
    List<CreateReturnItemDto> Items
) : IRequest<OperationResult<int>>;
