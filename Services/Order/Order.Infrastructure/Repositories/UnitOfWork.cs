using Microsoft.EntityFrameworkCore.Storage;
using Order.Application.Interface.Repositories;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OrderDbContext _context;
        private IOrderRepository? _orders;
        private IOrderItemRepository? _orderItems;
        private IOrderInboxRepository? _inboxMessages;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(OrderDbContext context)
        {
            _context = context;
        }

        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IOrderItemRepository OrderItems => _orderItems ??= new OrderItemRepository(_context);
        public IOrderInboxRepository InboxMessages => _inboxMessages ??= new OrderInboxRepository(_context);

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
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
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
            GC.SuppressFinalize(this);
        }
    }
}
