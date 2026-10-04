using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Activity : BaseEntity<int>
{
    public string EntityType { get; set; } // e.g., "Project", "Invoice", "Client", "Transaction"
    public int? EntityId { get; set; }     // Optional: the ID of the related entity
    public string Title { get; set; }
    public string Description { get; set; }
    public string IconColor { get; set; }  // e.g., "bg-green-500"
}