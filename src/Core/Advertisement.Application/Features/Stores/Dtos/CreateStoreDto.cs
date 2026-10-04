namespace Advertisement.Application.Features.Stores.Dtos;

public record CreateStoreDto(
    string Name,
    string Address,
    string ContactPersonName,
    string ContactPersonEmail,
    string ContactPersonMobile,
    int Status
);
