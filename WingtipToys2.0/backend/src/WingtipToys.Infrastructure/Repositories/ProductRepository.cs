using Microsoft.EntityFrameworkCore;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;
using WingtipToys.Infrastructure.Data;

namespace WingtipToys.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(WingtipToysDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _dbSet
            .Include(p => p.Category)
            .Where(p => p.CategoryID == categoryId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var lowerSearchTerm = searchTerm.ToLower();
        
        return await _dbSet
            .Include(p => p.Category)
            .Where(p => p.ProductName.ToLower().Contains(lowerSearchTerm) ||
                       p.Description.ToLower().Contains(lowerSearchTerm))
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 10)
    {
        return await _dbSet
            .Include(p => p.Category)
            .OrderBy(p => p.ProductID)
            .Take(count)
            .ToListAsync();
    }

    public override async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbSet
            .Include(p => p.Category)
            .ToListAsync();
    }

    public override async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductID == id);
    }
}
