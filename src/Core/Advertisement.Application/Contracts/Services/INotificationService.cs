using Advertisement.Application.Enums;

namespace Advertisement.Application.Contracts.Services
{
    public interface INotificationService
    {
        Task SendAsync(string title, string body, List<string> tokens, NotificationTypesEnum type);
    }
}
