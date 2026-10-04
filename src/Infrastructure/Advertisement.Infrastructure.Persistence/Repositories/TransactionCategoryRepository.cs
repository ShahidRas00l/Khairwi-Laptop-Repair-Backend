using Advertisement.Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class TransactionCategoryRepository(ApplicationDbContext dbContext) : ITransactionCategoryRepository
{
    public async Task<List<Domain.Entities.TransactionCategory>> GetAllAsync()
    {
        return await dbContext.TransactionCategories
            .AsNoTracking()
            .ToListAsync();
    }
}
