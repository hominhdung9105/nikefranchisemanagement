using Microsoft.EntityFrameworkCore.Storage;
using Order.Application.Interface.Repositories;
using Order.Infrastructure.Persistence;
using System;

namespace Order.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OrderDbContext _context;
        private IOrderRepository? _orders;
        private IOrderItemRepository? _orderItems;
        private IReturnRequestRepository? _returnRequests;
        private IReturnRequestItemRepository? _returnRequestItems;
        private IOrderStatusHistoryRepository? _orderStatusHistories;
        private ICartRepository? _carts;
        private ICartItemRepository? _cartItems;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(OrderDbContext context)
        {
            _context = context;
        }

        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IOrderItemRepository OrderItems => _orderItems ??= new OrderItemRepository(_context);
        public IReturnRequestRepository ReturnRequests => _returnRequests ??= new ReturnRequestRepository(_context);
        public IReturnRequestItemRepository ReturnRequestItems => _returnRequestItems ??= new ReturnRequestItemRepository(_context);
        public IOrderStatusHistoryRepository OrderStatusHistories => _orderStatusHistories ??= new OrderStatusHistoryRepository(_context);
        public ICartRepository Carts => _carts ??= new CartRepository(_context);
        public ICartItemRepository CartItems => _cartItems ??= new CartItemRepository(_context);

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
