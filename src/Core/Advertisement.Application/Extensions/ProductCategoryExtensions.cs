using Advertisement.Domain.Entities;

namespace Advertisement.Application.Extensions;

public static class ProductCategoryExtensions
{
    /// <summary>
    /// Determines if a product is a serialized item (Mobile, Laptop, Tablet)
    /// These items are tracked individually with unique identifiers
    /// </summary>
    public static bool IsSerializedItem(this Product product)
    {
        if (product.Category == null)
            return false;

        return product.Category.MainCategory == MainCategory.Mobile ||
               product.Category.MainCategory == MainCategory.Laptop ||
               product.Category.MainCategory == MainCategory.DeviceSale ||
               product.Category.MainCategory == MainCategory.Tablet;
    }

    /// <summary>
    /// Determines if a product is a non-serialized bulk item (Accessories, Case, Others)
    /// These items are managed in bulk quantities with batch tracking
    /// </summary>
    public static bool IsNonSerializedItem(this Product product)
    {
        if (product.Category == null)
            return false;

        return product.Category.MainCategory == MainCategory.Accessories ||
               product.Category.MainCategory == MainCategory.Case ||
               product.Category.MainCategory == MainCategory.ShopRepair ||
               product.Category.MainCategory == MainCategory.LabRepair ||
               product.Category.MainCategory == MainCategory.Others;
    }

    /// <summary>
    /// Determines if a main category represents serialized items
    /// </summary>
    public static bool IsSerializedCategory(this MainCategory mainCategory)
    {
        return mainCategory == MainCategory.Mobile ||
               mainCategory == MainCategory.Laptop ||
               mainCategory == MainCategory.DeviceSale ||
               mainCategory == MainCategory.Tablet;
    }

    /// <summary>
    /// Determines if a main category represents non-serialized bulk items
    /// </summary>
    public static bool IsNonSerializedCategory(this MainCategory mainCategory)
    {
        return mainCategory == MainCategory.Accessories ||
               mainCategory == MainCategory.Case ||
               mainCategory == MainCategory.LabRepair ||
               mainCategory == MainCategory.ShopRepair ||
               mainCategory == MainCategory.Others;
    }

    /// <summary>
    /// Gets the appropriate stock quantity for a product category
    /// Serialized items should always have stock quantity of 1 per unit
    /// </summary>
    public static int GetDefaultStockQuantity(this Product product)
    {
        return product.IsSerializedItem() ? 1 : product.Stock;
    }

    /// <summary>
    /// Determines if device logging should be enabled for this product
    /// Only serialized items (Mobile, Laptop, Tablet) require device logging
    /// </summary>
    public static bool RequiresDeviceLogging(this Product product)
    {
        return product.IsSerializedItem();
    }
}