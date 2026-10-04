#nullable enable
namespace Advertisement.Application.Features.Suppliers.Dtos;

public record SupplierLookupResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int SortNumber { get; set; }
}
