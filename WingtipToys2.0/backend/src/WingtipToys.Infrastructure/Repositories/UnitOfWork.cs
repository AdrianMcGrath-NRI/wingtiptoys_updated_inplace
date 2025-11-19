using Microsoft.EntityFrameworkCore.Storage;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;
using WingtipToys.Infrastructure.Data;

namespace WingtipToys.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly WingtipToysDbContext _context;
    private IDbContextTransaction? _transaction;

    public IProductRepository Products { get; }
    public IRepository<Category> Categories { get; }
    public ICartRepository Cart { get; }
    public IOrderRepository Orders { get; }
    public IRepository<OrderDetail> OrderDetails { get; }

    public UnitOfWork(WingtipToysDbContext context)
    {
        _context = context;
        Products = new ProductRepository(_context);
        Categories = new Repository<Category>(_context);
        Cart = new CartRepository(_context);
        Orders = new OrderRepository(_context);
        OrderDetails = new Repository<OrderDetail>(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
