namespace Advertisement.Application.Features.Stores.Dtos;

public record UpdateStoreDto(
    int Id,
    string Name,
    string Address,
    string ContactPersonName,
    string ContactPersonEmail,
    string ContactPersonMobile,
    int Status,
    string? WhatsAppNumber,
    string? StoreHours
);
