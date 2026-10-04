using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Advertisement.Application.Contracts.Services;
using Advertisement.Infrastructure.Persistence.Services.Dojo;

namespace Advertisement.Infrastructure.Persistence.Services;

public class DojoPaymentService(IHttpClientFactory httpClientFactory, DojoSettings settings) : IDojoPaymentService
{
    public const string HttpClientName = "Dojo";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<DojoTerminalDto>> GetAvailableTerminalsAsync(string apiKey, string softwareHouseId, string resellerId, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);

        using var request = new HttpRequestMessage(HttpMethod.Get, "terminals?statuses=Available");
        request.Headers.Add("version", settings.Version);
        request.Headers.Add("software-house-id", softwareHouseId);
        request.Headers.Add("reseller-id", resellerId);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", apiKey);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var terminals = await response.Content.ReadFromJsonAsync<List<DojoTerminalDto>>(JsonOptions, cancellationToken);
        return terminals ?? [];
    }

    public async Task<DojoPaymentIntentDto> CreatePaymentIntentAsync(string apiKey, decimal amount, string currencyCode, string reference, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);

        var payload = new
        {
            amount = new
            {
                value = (long)Math.Round(amount * 100, MidpointRounding.AwayFromZero),
                currencyCode
            },
            reference,
            paymentMethods = new[] { "Card", "Wallet" }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "payment-intents")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("version", settings.Version);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", apiKey);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var paymentIntent = await response.Content.ReadFromJsonAsync<DojoPaymentIntentDto>(JsonOptions, cancellationToken);
        return paymentIntent ?? throw new InvalidOperationException("Dojo did not return a payment intent");
    }

    public async Task<DojoPaymentIntentDto> GetPaymentIntentAsync(string apiKey, string paymentIntentId, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);

        using var request = new HttpRequestMessage(HttpMethod.Get, $"payment-intents/{paymentIntentId}");
        request.Headers.Add("version", settings.Version);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", apiKey);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var paymentIntent = await response.Content.ReadFromJsonAsync<DojoPaymentIntentDto>(JsonOptions, cancellationToken);
        return paymentIntent ?? throw new InvalidOperationException("Dojo did not return a payment intent");
    }

    public async Task<DojoTerminalSessionDto> CreateTerminalSessionAsync(string apiKey, string softwareHouseId, string resellerId, string terminalId, string paymentIntentId, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);

        var payload = new
        {
            terminalId,
            details = new
            {
                sale = new { paymentIntentId },
                sessionType = "Sale"
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "terminal-sessions")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("version", settings.Version);
        request.Headers.Add("software-house-id", softwareHouseId);
        request.Headers.Add("reseller-id", resellerId);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", apiKey);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var session = await response.Content.ReadFromJsonAsync<DojoTerminalSessionDto>(JsonOptions, cancellationToken);
        return session ?? new DojoTerminalSessionDto();
    }
}
