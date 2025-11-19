using Microsoft.EntityFrameworkCore;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;
using WingtipToys.Infrastructure.Data;

namespace WingtipToys.Infrastructure.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(WingtipToysDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Order>> GetOrdersByUsernameAsync(string username)
    {
        return await _dbSet
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Where(o => o.Username == username)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
    {
        return await _dbSet
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }
}
