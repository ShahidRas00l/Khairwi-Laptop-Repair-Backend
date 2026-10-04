namespace Advertisement.Application.Features.Suppliers.Dtos;

public record TopSupplierResponse
{
    public int Id { get; set; }

    public string Name { get; set; }
  
    public int TotalProducts { get; set; }
}
