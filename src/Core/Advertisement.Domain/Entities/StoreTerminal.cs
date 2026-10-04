using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class StoreTerminal : BaseEntity<int>
{
    public string DojoTerminalId { get; set; } = string.Empty;
    public string Tid { get; set; } = string.Empty;
    public string? Status { get; set; }
    public Store? Store { get; set; }
}
