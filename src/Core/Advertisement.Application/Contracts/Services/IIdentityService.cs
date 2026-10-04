namespace Advertisement.Application.Contracts.Services;

public interface IIdentityService
{
    int GetUserId();

    int? GetStoreId();
}
