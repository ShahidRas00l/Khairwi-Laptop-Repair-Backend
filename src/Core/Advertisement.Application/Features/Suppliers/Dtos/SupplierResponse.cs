#nullable enable
namespace Advertisement.Application.Features.Suppliers.Dtos;

public class SupplierResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public string Notes { get; set; } = default!;

    public string ContactPersonName { get; set; } = default!;

    public string ContactPersonEmail { get; set; } = default!;

    public string ContactPersonMobile { get; set; } = default!;

    public int Status { get; set; } // 0 = inactive, 1 = active

    public int SortNumber { get; set; }
}
