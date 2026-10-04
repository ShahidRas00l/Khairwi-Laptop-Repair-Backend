namespace Advertisement.Web.Api.Dtos;

public record ProductImportDto
{
    public string Name { get; set; }
    public string ModelNumber { get; set; }
    public string Description { get; set; }
    public string PurchasedPrice { get; set; }
    public string SellingPrice { get; set; }
    public string Profit { get; set; }
    public string? Discount { get; set; }
    public string? IMEI1 { get; set; }
    public string? IMEI2 { get; set; }
    public string? RAM { get; set; }
    public string? StorageCapacity { get; set; }
    public string? Warranty { get; set; }
    public string Color { get; set; }
    public string Status { get; set; }
    public string Stock { get; set; }
    public string SupplierName { get; set; }
    public string BrandName { get; set; }
    public string CategoryName { get; set; }
    public string CaseType { get; set; }
    public string CaseSeries { get; set; }
}
