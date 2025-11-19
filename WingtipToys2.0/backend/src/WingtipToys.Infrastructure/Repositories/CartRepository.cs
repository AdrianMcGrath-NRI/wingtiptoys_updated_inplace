using Microsoft.EntityFrameworkCore;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;
using WingtipToys.Infrastructure.Data;

namespace WingtipToys.Infrastructure.Repositories;

public class CartRepository : Repository<CartItem>, ICartRepository
{
    public CartRepository(WingtipToysDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsByCartIdAsync(string cartId)
    {
        return await _dbSet
            .Include(c => c.Product)
                .ThenInclude(p => p!.Category)
            .Where(c => c.CartId == cartId)
            .ToListAsync();
    }

    public async Task<CartItem?> GetCartItemAsync(string cartId, int productId)
    {
        return await _dbSet
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.CartId == cartId && c.ProductId == productId);
    }

    public async Task ClearCartAsync(string cartId)
    {
        var items = await _dbSet.Where(c => c.CartId == cartId).ToListAsync();
        _dbSet.RemoveRange(items);
    }

    public async Task<decimal> GetCartTotalAsync(string cartId)
    {
        var items = await _dbSet
            .Include(c => c.Product)
            .Where(c => c.CartId == cartId)
            .ToListAsync();

        return items.Sum(item => (decimal)(item.Product?.UnitPrice ?? 0) * item.Quantity);
    }
}
