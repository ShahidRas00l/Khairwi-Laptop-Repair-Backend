namespace Advertisement.Application.Contracts.Services;

public record DojoWebhookPayloadDto
{
    public string Id { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string? AccountId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DojoWebhookDataDto Data { get; set; } = new();
}

public record DojoWebhookDataDto
{
    public string PaymentIntentId { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? CaptureMode { get; set; }
}
