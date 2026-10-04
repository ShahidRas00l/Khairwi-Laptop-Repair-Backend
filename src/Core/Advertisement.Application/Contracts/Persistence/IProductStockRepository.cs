using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IProductStockRepository
{
    Task AddRangeAsync(List<ProductStock> stocks, CancellationToken ct = default);
    Task AddAsync(ProductStock stock, CancellationToken ct = default);
    Task UpdateAsync(ProductStock stock, CancellationToken ct = default);
    Task DeleteAsync(ProductStock stock, CancellationToken ct = default);
    Task<List<ProductStock>> GetByProductIdAsync(int productId, CancellationToken ct = default, int? storeId = null);
    Task<List<ProductStock>> GetByProductIdWithVariantAsync(int productId, int? variantId = null, CancellationToken ct = default, int? storeId = null);
    Task<List<ProductStock>> GetByInvoiceNumberAsync(string invoiceNumber, CancellationToken ct = default);
    Task<ProductStock?> GetByIdAsync(int id, CancellationToken ct = default);
}
