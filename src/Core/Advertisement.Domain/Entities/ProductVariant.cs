using Advertisement.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Advertisement.Domain.Entities;

public class ProductVariant : BaseEntity<int>
{
    public int ProductId { get; set; }
    public int ColorId { get; set; }
    public int ModelId { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
    public Color Color { get; set; } = null!;
    public Model Model { get; set; } = null!;

    // not mapping properties productName, colorName, modelName
    [NotMapped]
    public string ProductName => Product.Name;
    [NotMapped]
    public string ColorName => Color.Name;
    [NotMapped]
    public string ModelName => Model.Name;
}
