using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class DefaultProductSetting : BaseEntity<int>
{
    public decimal? SalePrice { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
