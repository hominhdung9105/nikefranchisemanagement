using SupplyRequest.Domain.Entities;
using SupplyRequest.Domain.Enums;
using System;
using System.Collections.Generic;

namespace SupplyRequest.Application.Interface.Repositories
{
    public interface ISupplyRequestRepository
    {
        Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetAllAsync();
        Task<SupplyRequest.Domain.Entities.SupplyRequest> AddAsync(SupplyRequest.Domain.Entities.SupplyRequest entity);
        Task UpdateAsync(SupplyRequest.Domain.Entities.SupplyRequest entity);
        Task DeleteAsync(SupplyRequest.Domain.Entities.SupplyRequest entity);
        Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetByCodeAsync(string code);
        Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetRequestWithItemsAsync(Guid id);
        Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByStoreIdAsync(Guid storeId);
        Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByRequesterIdAsync(Guid requesterId);
        Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByStatusAsync(SupplyRequestStatus status);
        Task<bool> ExistsByCodeAsync(string code);
    }
}
