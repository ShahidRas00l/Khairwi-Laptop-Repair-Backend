using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Enums;

namespace Advertisement.Infrastructure.Persistence.Services
{
    public class NotificationService : INotificationService
    {
        public NotificationService()
        {

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "serviceAccountKey.json");

            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", filePath);

            try
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(filePath)
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }

        public async Task SendAsync(string title, string body, List<string> tokens, NotificationTypesEnum type)
        {
            try
            {
                // Create the message payload
                var notification = new Notification
                {
                    Title = title,
                    Body = body
                };

                var data = new Dictionary<string, string>
                {
                    { "title", title },
                    { "body", body },
                    { "type", type.GetHashCode().ToString() }
                };

                var messageToSend = new MulticastMessage
                {
                    Tokens = tokens,
                    Data = data
                };

                // Send the notification
                var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(messageToSend);

                // Log the result
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Logs.txt");
                File.AppendAllText(filePath, $"Success: {response.SuccessCount} messages were sent successfully" + Environment.NewLine);
            }
            catch (FirebaseMessagingException ex)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Logs.txt");
                File.AppendAllText(filePath, "Error: " + ex.ToString() + Environment.NewLine);
                throw;
            }
        }
    }
}
