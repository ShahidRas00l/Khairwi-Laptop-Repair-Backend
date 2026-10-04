using Advertisement.Infrastructure.Persistence;
using Advertisement.Web.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Web.Api.Services;

public class ImportDataService
{
    public static async Task ImoportProducts(List<ProductImportDto> productImports, ApplicationDbContext dbContext, int storeId)
    {
        var brands = await dbContext.Brands.Where(x => x.StoreId == storeId).ToListAsync();

        var caseTypes = await dbContext.CaseTypes.Where(x => x.StoreId == storeId).ToListAsync();

        var caseSerieses = await dbContext.CaseSeries.Where(x => x.StoreId == storeId).ToListAsync();

        var categories = await dbContext.Categories.Where(x => x.StoreId == storeId).ToListAsync();

        var suppliers = await dbContext.Suppliers.Where(x => x.StoreId == storeId).ToListAsync();

        var products = new List<Domain.Entities.Product>();

        foreach (var product in productImports)
        {
            if (string.IsNullOrEmpty(product.CaseType))
                product.CaseType = product.Name;
            if (string.IsNullOrEmpty(product.CaseSeries))
                product.CaseSeries = product.ModelNumber + " Series";

            var brandId = brands.FirstOrDefault(x => x.Name.Equals(product.BrandName, StringComparison.CurrentCultureIgnoreCase))?.Id;
            var caseTypeId = caseTypes.FirstOrDefault(x => x.Name.Equals(product.CaseType, StringComparison.CurrentCultureIgnoreCase))?.Id;
            var caseSeriesId = caseSerieses.FirstOrDefault(x => x.Name.Equals(product.CaseSeries, StringComparison.CurrentCultureIgnoreCase))?.Id;
            var categoryId = categories.FirstOrDefault(x => x.Name.Equals(product.CategoryName, StringComparison.CurrentCultureIgnoreCase))?.Id;
            var supplierId = suppliers.FirstOrDefault(x => x.Name.Equals(product.SupplierName, StringComparison.CurrentCultureIgnoreCase))?.Id;

            var newProduct = new Domain.Entities.Product
            {
                Name = product.Name,
                ModelNumber = product.ModelNumber,
                Description = product.Description,
                PurchasedPrice = Decimal.Parse(product.PurchasedPrice),
                SellingPrice = Decimal.Parse(product.SellingPrice),
                Profit = Decimal.Parse(product.Profit),
                Discount = 0,
                Imei1 = product.IMEI1,
                Imei2 = product.IMEI2,
                Ram = product.RAM,
                StorageCapacity = product.StorageCapacity,
                Warranty = product.Warranty,
                Color = product.Color,
                Status = 1,
                Stock = int.Parse(product.Stock),
                BrandId = (int)brandId,
                CaseTypeId = caseTypeId,
                CaseSeriesId = caseSeriesId,
                CategoryId = (int)categoryId,
                SupplierId = supplierId,
                StoreId = storeId
            };

            products.Add(newProduct);
        }

        await dbContext.Products.AddRangeAsync(products);
        await dbContext.SaveChangesAsync();
    }
}
