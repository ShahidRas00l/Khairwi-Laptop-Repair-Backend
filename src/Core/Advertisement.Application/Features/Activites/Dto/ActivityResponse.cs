namespace Advertisement.Application.Features.Activites.Dto;

public record ActivityResponse
{
    public int Id { get; set; }
    public string EntityType { get; set; } // e.g., "Project", "Invoice", "Client", "Transaction"
    public int? EntityId { get; set; }     // Optional: the ID of the related entity
    public string Title { get; set; }
    public string Description { get; set; }
    public string IconColor { get; set; }  // e.g., "bg-green-500"
    public DateTime CreatedTime { get; set; }
}
