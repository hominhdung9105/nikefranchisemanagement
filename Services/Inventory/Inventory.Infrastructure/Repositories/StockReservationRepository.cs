using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class StockReservationRepository : IStockReservationRepository
    {
        private readonly InventoryDbContext _context;

        public StockReservationRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StockReservation?> GetByIdAsync(Guid id)
        {
            return await _context.StockReservations
                .Include(r => r.Store)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<StockReservation?> GetByOrderIdAsync(Guid orderId)
        {
            return await _context.StockReservations
                .Include(r => r.Store)
                .FirstOrDefaultAsync(r => r.OrderId == orderId);
        }

        public async Task<StockReservation?> GetByOrderAndVariantAsync(Guid orderId, Guid variantId)
        {
            return await _context.StockReservations
                .FirstOrDefaultAsync(r => r.OrderId == orderId && r.ProductVariantId == variantId);
        }

        public async Task<IReadOnlyList<StockReservation>> GetByOrderIdWithDetailsAsync(Guid orderId)
        {
            return await _context.StockReservations
                .Include(r => r.Store)
                .Where(r => r.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<StockReservation>> GetExpiredReservationsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.StockReservations
                .Where(r => r.Status == ReservationStatus.Active && r.ExpiresAt <= now)
                .ToListAsync();
        }

        public async Task<StockReservation> AddAsync(StockReservation reservation)
        {
            await _context.StockReservations.AddAsync(reservation);
            return reservation;
        }

        public async Task UpdateAsync(StockReservation reservation)
        {
            _context.Entry(reservation).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(StockReservation reservation)
        {
            _context.StockReservations.Remove(reservation);
            await Task.CompletedTask;
        }
    }
}
