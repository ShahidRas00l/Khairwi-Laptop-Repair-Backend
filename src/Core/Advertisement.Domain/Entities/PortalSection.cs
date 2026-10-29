using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class PortalSection : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public PortalSectionType Type { get; set; }
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int MaxItems { get; set; } = 10;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
