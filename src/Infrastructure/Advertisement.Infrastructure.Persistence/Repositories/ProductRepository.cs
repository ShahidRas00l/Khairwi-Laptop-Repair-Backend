using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ProductRepository(ApplicationDbContext db, IMapper mapper) : IProductRepository
{
    private static readonly MainCategory[] SerializedMainCategories =
    [
        MainCategory.Mobile,
        MainCategory.Laptop,
        MainCategory.DeviceSale,
        MainCategory.Tablet
    ];

    private static bool IsSerializedMainCategory(MainCategory mainCategory)
        => SerializedMainCategories.Contains(mainCategory);

    // Catalog discount is a percentage (e.g. 10 = 10% off the selling price)
    private static decimal EffectivePrice(ProductResponse p)
    {
        var discount = p.Discount ?? 0;
        return discount > 0 ? p.SellingPrice * (1 - discount / 100m) : p.SellingPrice;
    }

    public async Task CreateAsync(Product project)
    {
        await db.Products.AddAsync(project);
        await db.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<ProductResponse>> GetAllAsync(ProductsPageParameters pageParameters)
    {
        var storeId = pageParameters.StoreId ?? 0;
        var includeDefaultData = storeId == 0 || await db.Stores
            .Where(s => s.Id == storeId && s.DeletedTime == null)
            .Select(s => s.ShowDefaultData)
            .FirstOrDefaultAsync();

        var query = db.Products
            .Include(p => p.Supplier)
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.CaseType)
            .Include(p => p.CaseSeries)
            .Where(p => p.DeletedTime == null)
            .Where(p => storeId == 0
                ? p.IsDefault
                : includeDefaultData
                    ? (p.StoreId == storeId || p.IsDefault)
                    : p.StoreId == storeId)
            .Where(p => !(SerializedMainCategories.Contains(p.Category.MainCategory) && p.Stock == 0))
            .AsQueryable();

        if (storeId != 0 && includeDefaultData)
        {
            query = query.Where(p => !(p.IsDefault && db.DefaultProductSettings
                .Any(s => s.StoreId == storeId && s.ProductId == p.Id && s.DeletedTime != null)));
        }

        query = query.Include(p => p.ProductStocks.Where(ps => ps.DeletedTime == null && ps.StoreId == storeId));

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(p => p.Status == pageParameters.Status.Value);
        }

        if (pageParameters.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == pageParameters.BrandId.Value);
        }

        if (pageParameters.BrandIds is { Count: > 0 })
        {
            query = query.Where(p => p.BrandId.HasValue && pageParameters.BrandIds.Contains(p.BrandId.Value));
        }

        if (pageParameters.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == pageParameters.CategoryId.Value);
        }

        if (pageParameters.MainCategory.HasValue)
        {
            var mainCategory = (MainCategory)pageParameters.MainCategory.Value;
            query = query.Where(p => p.Category.MainCategory == mainCategory);
        }

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(p => p.Name.Contains(pageParameters.Search));
        }

        query = query
            .OrderBy(p => p.SortNumber == 0 ? 1 : 0)
            .ThenBy(p => p.SortNumber)
            .ThenBy(p => p.Name);

        var totalCountBeforeStockFilter = await query.CountAsync();

        var products = await query.ToListAsync();
        var productResponses = mapper.Map<List<ProductResponse>>(products);

        if (storeId != 0 && includeDefaultData)
        {
            var defaultProductIds = productResponses.Where(p => p.IsDefault).Select(p => p.Id).ToList();
            if (defaultProductIds.Count > 0)
            {
                var priceOverrides = await db.DefaultProductSettings
                    .Where(s => s.StoreId == storeId && s.DeletedTime == null && s.SalePrice.HasValue && defaultProductIds.Contains(s.ProductId))
                    .ToDictionaryAsync(s => s.ProductId, s => s.SalePrice!.Value);

                foreach (var response in productResponses)
                {
                    if (response.IsDefault && priceOverrides.TryGetValue(response.Id, out var salePrice))
                    {
                        response.SellingPrice = salePrice;
                    }
                }
            }

            var nonSerializedProductIds = productResponses
                .Where(p => !IsSerializedMainCategory(p.MainCategory))
                .Select(p => p.Id)
                .ToList();

            if (nonSerializedProductIds.Count > 0)
            {
                var stockByProductId = await db.ProductStocks
                    .Where(ps => ps.DeletedTime == null && ps.StoreId == storeId && nonSerializedProductIds.Contains(ps.ProductId))
                    .GroupBy(ps => ps.ProductId)
                    .Select(g => new { ProductId = g.Key, Stock = g.Sum(x => x.RemainingQuantity) })
                    .ToDictionaryAsync(x => x.ProductId, x => x.Stock);

                foreach (var response in productResponses)
                {
                    if (!IsSerializedMainCategory(response.MainCategory))
                    {
                        response.Stock = stockByProductId.TryGetValue(response.Id, out var stock) ? stock : 0;
                    }
                }
            }
        }
        else if (storeId != 0)
        {
            var nonSerializedProductIds = productResponses
                .Where(p => !IsSerializedMainCategory(p.MainCategory))
                .Select(p => p.Id)
                .ToList();

            if (nonSerializedProductIds.Count > 0)
            {
                var stockByProductId = await db.ProductStocks
                    .Where(ps => ps.DeletedTime == null && ps.StoreId == storeId && nonSerializedProductIds.Contains(ps.ProductId))
                    .GroupBy(ps => ps.ProductId)
                    .Select(g => new { ProductId = g.Key, Stock = g.Sum(x => x.RemainingQuantity) })
                    .ToDictionaryAsync(x => x.ProductId, x => x.Stock);

                foreach (var response in productResponses)
                {
                    if (!IsSerializedMainCategory(response.MainCategory))
                    {
                        response.Stock = stockByProductId.TryGetValue(response.Id, out var stock) ? stock : 0;
                    }
                }
            }
        }

        // Price filter and sorting run on the mapped response so per-store price
        // overrides and catalog discounts are already reflected (portal menu)
        if (pageParameters.MinPrice.HasValue)
        {
            productResponses = [.. productResponses.Where(p => EffectivePrice(p) >= pageParameters.MinPrice.Value)];
        }

        if (pageParameters.MaxPrice.HasValue)
        {
            productResponses = [.. productResponses.Where(p => EffectivePrice(p) <= pageParameters.MaxPrice.Value)];
        }

        productResponses = pageParameters.SortBy switch
        {
            "price-asc" => [.. productResponses.OrderBy(EffectivePrice)],
            "price-desc" => [.. productResponses.OrderByDescending(EffectivePrice)],
            "savings" => [.. productResponses.OrderByDescending(p => p.Discount ?? 0)],
            "name" => [.. productResponses.OrderBy(p => p.Name)],
            _ => productResponses,
        };

        // Apply IsMenu filter after stock calculation
        if (pageParameters.IsMenu)
        {
            productResponses = [.. productResponses.Where(p => p.Stock > 0)];
        }

        var totalCount = pageParameters.IsMenu ? productResponses.Count : totalCountBeforeStockFilter;

        if (!pageParameters.IsExport && !pageParameters.IsMenu)
        {
            productResponses = [.. productResponses
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)];
        }

        return new PaginatedResponse<ProductResponse>(productResponses, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
    }

    public async Task<PaginatedResponse<ProductResponse>> GetSoldDevicesAsync(ProductsPageParameters pageParameters)
    {
        var storeId = pageParameters.StoreId ?? 0;

        var query = db.Products
            .Include(p => p.Supplier)
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.CaseType)
            .Include(p => p.CaseSeries)
            .Where(p => p.DeletedTime == null)
            .Where(p => p.StoreId == storeId && !p.IsDefault)
            .Where(p => SerializedMainCategories.Contains(p.Category.MainCategory) && p.Stock == 0)
            .AsQueryable();

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(p => p.Status == pageParameters.Status.Value);
        }

        if (pageParameters.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == pageParameters.BrandId.Value);
        }

        if (pageParameters.BrandIds is { Count: > 0 })
        {
            query = query.Where(p => p.BrandId.HasValue && pageParameters.BrandIds.Contains(p.BrandId.Value));
        }

        if (pageParameters.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == pageParameters.CategoryId.Value);
        }

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(p => p.Name.Contains(pageParameters.Search));
        }

        query = query
            .OrderBy(p => p.SortNumber == 0 ? 1 : 0)
            .ThenBy(p => p.SortNumber)
            .ThenBy(p => p.Name);

        var totalCount = await query.CountAsync();

        if (!pageParameters.IsExport && !pageParameters.IsMenu)
        {
            query = query
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize);
        }

        var products = await query.ToListAsync();
        var productResponses = mapper.Map<List<ProductResponse>>(products);

        return new PaginatedResponse<ProductResponse>(productResponses, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        return await db.Products
               .Include(p => p.Supplier)
               .Include(p => p.Brand)
               .Include(p => p.Category)
               .FirstOrDefaultAsync(p => p.Id == id && p.DeletedTime == null);
    }

    public async Task UpdateAsync(Product project)
    {
        db.Products.Update(project);

        await db.SaveChangesAsync();
    }

    public async Task ReduceStockAsync(List<CreateOrderItemDto> items)
    {
        // Group items by product id to handle duplicates in the order
        var grouped = items
            .GroupBy(i => i.Id)
            .Select(g => new { ProductId = g.Key, TotalQuantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = grouped.Select(g => g.ProductId).ToList();

        // Fetch all products involved in the order
        var products = await db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync();

        foreach (var product in products)
        {
            var totalQty = grouped.First(g => g.ProductId == product.Id).TotalQuantity;

            // Check if enough stock is available considering duplicates
            if (product.Stock < totalQty)
            {
                throw new InvalidOperationException($"Not enough stock for product ID {product.Id}");
            }

            // Reduce the stock by the total required quantity for this product
            product.Stock -= totalQty;
        }

        // Update all modified products
        db.Products.UpdateRange(products);

        // Save changes to database
        await db.SaveChangesAsync();
    }

    public async Task<List<string>> GetOutOfStockProductsAsync(List<CreateOrderItemDto> items, int? storeId = null)
    {
        var effectiveStoreId = storeId ?? 0;

        var grouped = items
            .GroupBy(i => i.Id)
            .Select(g => new { ProductId = g.Key, TotalQuantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = grouped.Select(g => g.ProductId).ToList();

        var productsQuery = db.Products
            .Where(p => p.DeletedTime == null && productIds.Contains(p.Id));

        if (effectiveStoreId != 0)
        {
            productsQuery = productsQuery
                .Where(p => p.StoreId == effectiveStoreId || p.IsDefault)
                .Where(p => !(p.IsDefault && db.DefaultProductSettings
                    .Any(s => s.StoreId == effectiveStoreId && s.ProductId == p.Id && s.DeletedTime != null)));
        }

        var products = await productsQuery
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Stock,
                p.IsDefault
            })
            .ToListAsync();

        var defaultProductIds = effectiveStoreId != 0
            ? products.Where(p => p.IsDefault).Select(p => p.Id).ToList()
            : [];

        Dictionary<int, int> defaultStockByProductId = new();
        if (defaultProductIds.Count > 0)
        {
            defaultStockByProductId = await db.ProductStocks
                .Where(ps => ps.DeletedTime == null && ps.StoreId == effectiveStoreId && defaultProductIds.Contains(ps.ProductId))
                .GroupBy(ps => ps.ProductId)
                .Select(g => new { ProductId = g.Key, Stock = g.Sum(x => x.RemainingQuantity) })
                .ToDictionaryAsync(x => x.ProductId, x => x.Stock);
        }

        var outOfStock = new List<string>();

        foreach (var product in products)
        {
            var requiredQty = grouped.First(g => g.ProductId == product.Id).TotalQuantity;
            var availableStock = product.IsDefault && effectiveStoreId != 0
                ? defaultStockByProductId.TryGetValue(product.Id, out var summedStock) ? summedStock : 0
                : product.Stock;

            if (availableStock < requiredQty)
            {
                outOfStock.Add(product.Name);
            }
        }

        return outOfStock;
    }

    public async Task<List<Product>> GetProductsAsync(List<int> productIds, int? storeId = null)
    {
        var effectiveStoreId = storeId ?? 0;

        var query = db.Products
            .Include(p => p.Category)
            .Where(p => p.DeletedTime == null && productIds.Contains(p.Id));

        if (effectiveStoreId != 0)
        {
            query = query
                .Where(p => p.StoreId == effectiveStoreId || p.IsDefault)
                .Where(p => !(p.IsDefault && db.DefaultProductSettings
                    .Any(s => s.StoreId == effectiveStoreId && s.ProductId == p.Id && s.DeletedTime != null)));
        }

        var products = await query.ToListAsync();

        if (effectiveStoreId != 0)
        {
            var defaultProductIds = products.Where(p => p.IsDefault).Select(p => p.Id).ToList();
            if (defaultProductIds.Count > 0)
            {
                var defaultStockByProductId = await db.ProductStocks
                    .Where(ps => ps.DeletedTime == null && ps.StoreId == effectiveStoreId && defaultProductIds.Contains(ps.ProductId))
                    .GroupBy(ps => ps.ProductId)
                    .Select(g => new { ProductId = g.Key, Stock = g.Sum(x => x.RemainingQuantity) })
                    .ToDictionaryAsync(x => x.ProductId, x => x.Stock);

                foreach (var product in products)
                {
                    if (product.IsDefault)
                    {
                        product.Stock = defaultStockByProductId.TryGetValue(product.Id, out var stock) ? stock : 0;
                    }
                }
            }
        }

        return products;
    }

    public async Task<int> GetMaxDefaultSortNumberAsync()
    {
        var maxSortNumber = await db.Products
            .Where(p => p.DeletedTime == null && p.IsDefault)
            .MaxAsync(p => (int?)p.SortNumber);

        return maxSortNumber ?? 0;
    }

    public async Task AddRangeAsync(List<Product> products)
    {
        await db.Products.AddRangeAsync(products);
        await db.SaveChangesAsync();
    }
}
