using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public record UpdateStoreDojoSettingsCommand(int StoreId, string? ApiKey, string? SoftwareHouseId, string? ResellerId) : IRequest<OperationResult<bool>>;
