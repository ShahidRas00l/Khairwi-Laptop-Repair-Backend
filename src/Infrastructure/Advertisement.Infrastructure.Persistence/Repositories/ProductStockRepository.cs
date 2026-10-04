using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ProductStockRepository(ApplicationDbContext db) : IProductStockRepository
{
    private readonly ApplicationDbContext _db = db;

    public async Task AddRangeAsync(List<ProductStock> stocks, CancellationToken ct = default)
    {
        await _db.ProductStocks.AddRangeAsync(stocks, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AddAsync(ProductStock stock, CancellationToken ct = default)
    {
        await _db.ProductStocks.AddAsync(stock, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ProductStock stock, CancellationToken ct = default)
    {
        _db.ProductStocks.Update(stock);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ProductStock stock, CancellationToken ct = default)
    {
        _db.ProductStocks.Remove(stock);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<ProductStock>> GetByProductIdAsync(int productId, CancellationToken ct = default, int? storeId = null)
    {
        var query = _db.ProductStocks
            .Where(ps => ps.ProductId == productId && ps.RemainingQuantity > 0)
            .AsQueryable();

        if (storeId.HasValue)
        {
            query = query.Where(ps => ps.StoreId == storeId.Value);
        }

        return await query
            .OrderBy(ps => ps.PurchasedDate)
            .ToListAsync(ct);
    }
    public async Task<List<ProductStock>> GetByProductIdWithVariantAsync(int productId, int? variantId = null, CancellationToken ct = default, int? storeId = null)
    {
        var query = _db.ProductStocks.Where(s => s.ProductId == productId);
        if (variantId.HasValue)
            query = query.Where(s => s.VariantId == variantId.Value);

        if (storeId.HasValue)
            query = query.Where(s => s.StoreId == storeId.Value);

        query = query.Include(s => s.Variant).ThenInclude(v => v.Model)
                  .Include(s => s.Variant)
                  .ThenInclude(v => v.Color);


        return await query.ToListAsync(ct);
    }

    public async Task<List<ProductStock>> GetByInvoiceNumberAsync(string invoiceNumber, CancellationToken ct = default)
    {
        return await _db.ProductStocks
            .Include(ps => ps.Product)
            .Where(ps => ps.InvoiceNumber == invoiceNumber)
            .OrderBy(ps => ps.PurchasedDate)
            .ToListAsync(ct);
    }

    public async Task<ProductStock?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.ProductStocks
            .FirstOrDefaultAsync(ps => ps.Id == id, ct);
    }
}
