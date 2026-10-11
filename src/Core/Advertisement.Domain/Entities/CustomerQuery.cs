using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class CustomerQuery : BaseEntity<int>
{
    public string Number { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public CustomerQueryStatus Status { get; set; } = CustomerQueryStatus.Open;
    public string? AdminReply { get; set; }
    public DateTime? RepliedTime { get; set; }

    public void Reply(string adminReply)
    {
        AdminReply = adminReply;
        RepliedTime = DateTime.UtcNow;
        Status = CustomerQueryStatus.Answered;
    }
}
