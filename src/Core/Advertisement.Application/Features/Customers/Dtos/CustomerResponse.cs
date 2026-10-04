namespace Advertisement.Application.Features.Customers.Dtos;

public record CustomerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int StoreId { get; set; }
}
