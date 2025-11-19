using WingtipToys.Core.Entities;

namespace WingtipToys.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IRepository<Category> Categories { get; }
    ICartRepository Cart { get; }
    IOrderRepository Orders { get; }
    IRepository<OrderDetail> OrderDetails { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
