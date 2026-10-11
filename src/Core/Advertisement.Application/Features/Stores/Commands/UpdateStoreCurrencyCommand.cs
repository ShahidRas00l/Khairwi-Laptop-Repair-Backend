using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record UpdateStoreCurrencyCommand(int StoreId, int CurrencyId) : IRequest<OperationResult<bool>>;
