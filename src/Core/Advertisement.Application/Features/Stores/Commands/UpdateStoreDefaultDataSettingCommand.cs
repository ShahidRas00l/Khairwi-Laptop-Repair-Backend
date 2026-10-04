using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record UpdateStoreDefaultDataSettingCommand(int StoreId, bool ShowDefaultData) : IRequest<OperationResult<bool>>;
