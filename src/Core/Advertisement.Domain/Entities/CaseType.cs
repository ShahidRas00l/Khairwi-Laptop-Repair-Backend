using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class CaseType : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Product> Products { get; set; }
    public Store Store { get; set; } = default!;
}
