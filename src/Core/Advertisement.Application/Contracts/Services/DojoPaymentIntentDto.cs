namespace Advertisement.Application.Contracts.Services;

public record DojoPaymentIntentDto
{
    public string Id { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
}
