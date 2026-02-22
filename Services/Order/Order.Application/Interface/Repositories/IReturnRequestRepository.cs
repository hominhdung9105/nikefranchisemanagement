using Order.Domain.Entities;
using Order.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Order.Application.Interface.Repositories
{
    public interface IReturnRequestRepository
    {
        Task<ReturnRequest?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<ReturnRequest>> GetAllAsync();
        Task<ReturnRequest> AddAsync(ReturnRequest entity);
        Task UpdateAsync(ReturnRequest entity);
        Task DeleteAsync(ReturnRequest entity);
        Task<ReturnRequest?> GetReturnRequestWithItemsAsync(Guid id);
        Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByOrderIdAsync(Guid orderId);
        Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByCustomerIdAsync(Guid customerId);
        Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByStatusAsync(ReturnRequestStatus status);
    }
}
