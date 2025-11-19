using WingtipToys.Core.Entities;

namespace WingtipToys.Core.Interfaces;

public interface ICartRepository : IRepository<CartItem>
{
    Task<IEnumerable<CartItem>> GetCartItemsByCartIdAsync(string cartId);
    Task<CartItem?> GetCartItemAsync(string cartId, int productId);
    Task ClearCartAsync(string cartId);
    Task<decimal> GetCartTotalAsync(string cartId);
}
