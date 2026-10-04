namespace Advertisement.Application.Contracts.Services;

public interface IDojoPaymentService
{
    Task<List<DojoTerminalDto>> GetAvailableTerminalsAsync(string apiKey, string softwareHouseId, string resellerId, CancellationToken cancellationToken = default);

    Task<DojoPaymentIntentDto> CreatePaymentIntentAsync(string apiKey, decimal amount, string currencyCode, string reference, CancellationToken cancellationToken = default);

    Task<DojoPaymentIntentDto> GetPaymentIntentAsync(string apiKey, string paymentIntentId, CancellationToken cancellationToken = default);

    Task<DojoTerminalSessionDto> CreateTerminalSessionAsync(string apiKey, string softwareHouseId, string resellerId, string terminalId, string paymentIntentId, CancellationToken cancellationToken = default);
}
