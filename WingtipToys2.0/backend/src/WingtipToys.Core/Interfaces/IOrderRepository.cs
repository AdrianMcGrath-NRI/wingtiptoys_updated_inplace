using WingtipToys.Core.Entities;

namespace WingtipToys.Core.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUsernameAsync(string username);
    Task<Order?> GetOrderWithDetailsAsync(int orderId);
}
