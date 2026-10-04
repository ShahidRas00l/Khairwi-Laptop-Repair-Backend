using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class CaseSeries : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public Store Store { get; set; } = default!;

    public ICollection<Product> Products { get; set; }
}
