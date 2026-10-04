namespace Advertisement.Application.Features.Stores.Dtos;

public record UpdateStoreDojoSettingsDto(string? ApiKey, string? SoftwareHouseId, string? ResellerId, int? StoreId);
