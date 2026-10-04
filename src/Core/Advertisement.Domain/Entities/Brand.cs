using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int? StoreId { get; set; }
    public ICollection<Product> Products { get; set; }
}
