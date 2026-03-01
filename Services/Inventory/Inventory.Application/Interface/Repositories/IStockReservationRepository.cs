using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Application.Interface.Repositories
{
    public interface IStockReservationRepository
    {
        Task<StockReservation?> GetByIdAsync(Guid id);
        Task<StockReservation?> GetByOrderIdAsync(Guid orderId);
        Task<StockReservation?> GetByOrderAndVariantAsync(Guid orderId, Guid variantId);
        Task<IReadOnlyList<StockReservation>> GetByOrderIdWithDetailsAsync(Guid orderId);
        Task<IReadOnlyList<StockReservation>> GetExpiredReservationsAsync();
        Task<StockReservation> AddAsync(StockReservation reservation);
        Task UpdateAsync(StockReservation reservation);
        Task DeleteAsync(StockReservation reservation);
    }
}
