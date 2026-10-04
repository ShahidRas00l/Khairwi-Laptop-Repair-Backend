namespace Advertisement.Application.Features.PaidOut.Dto;

public record PaidOutResponse
{
    public int Id { get; set; }

    public string Description { get; set; }

    public decimal Amount { get; set; }

    public int? PurchaseId { get; set; }

    public DateTime CreatedTime { get; set; }
}
