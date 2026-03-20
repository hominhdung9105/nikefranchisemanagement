using Inventory.Application.DTOs;
using Inventory.Application.Interface.Repositories;
using Inventory.Application.Interface.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

using Inventory.Application.Services;
using Shared.Common.Dtos;

namespace Inventory.Application.Services
{
    public class AdminStoreService : IAdminStoreService
    {
        private readonly IStoreRepository _storeRepo;
        private readonly IStoreStatusHistoryRepository _historyRepo;
        private readonly IUnitOfWork _unitOfWork;

        // Valid transitions table (from → allowed targets)
        private static readonly Dictionary<StoreStatus, HashSet<StoreStatus>> _validTransitions = new()
        {
            [StoreStatus.Construction] = new() { StoreStatus.Finishing },
            [StoreStatus.Finishing]    = new() { StoreStatus.Inspection },
            [StoreStatus.Inspection]   = new() { StoreStatus.Operational },
            [StoreStatus.Operational]  = new() { StoreStatus.Suspended, StoreStatus.Closed },
            [StoreStatus.Suspended]    = new() { StoreStatus.Operational },
            [StoreStatus.Closed]       = new()  // terminal state
        };

        public AdminStoreService(
            IStoreRepository storeRepo,
            IStoreStatusHistoryRepository historyRepo,
            IUnitOfWork unitOfWork)
        {
            _storeRepo = storeRepo;
            _historyRepo = historyRepo;
            _unitOfWork = unitOfWork;
        }

        // ────────────────────────────────────────────────────────────────
        // Task 2.7 — Tạo Store mới
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<StoreResponse>> CreateStoreAsync(CreateStoreRequest request, Guid adminUserId)
        {
            // Validate ContractId hasn't already been assigned a Store
            var contractAlreadyHasStore = await _storeRepo.ExistsByContractIdAsync(request.ContractId);
            if (contractAlreadyHasStore)
                return OperationResult<StoreResponse>.Fail("This contract already has a store assigned to it");

            var store = new Store
            {
                Id = Guid.NewGuid(),
                FranchiseeId = request.FranchiseeId,
                ContractId = request.ContractId,
                Name = request.Name,
                AddressLine = request.AddressLine,
                City = request.City,
                Region = request.Region,
                Area = request.Area,
                Phone = request.Phone,
                Email = request.Email,
                Status = StoreStatus.Construction,
                StatusUpdatedBy = adminUserId,
                StatusUpdatedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _storeRepo.AddAsync(store);

            // Create initial StoreStatusHistory: null → Construction
            var firstHistory = new StoreStatusHistory
            {
                Id = Guid.NewGuid(),
                StoreId = store.Id,
                FromStatus = null,
                ToStatus = StoreStatus.Construction,
                Note = "Store created",
                ChangedBy = adminUserId,
                ChangedAt = DateTime.UtcNow
            };

            await _historyRepo.AddAsync(firstHistory);
            await _unitOfWork.SaveChangesAsync();

            // TODO: Notify Franchisee

            var response = new StoreResponse
            {
                Id = store.Id,
                FranchiseeId = store.FranchiseeId,
                ContractId = store.ContractId,
                Name = store.Name,
                AddressLine = store.AddressLine,
                City = store.City,
                Region = store.Region,
                Area = store.Area,
                Phone = store.Phone,
                Email = store.Email,
                Status = store.Status.ToString(),
                CreatedAt = store.CreatedAt
            };

            return OperationResult<StoreResponse>.Ok(response);
        }

        // ────────────────────────────────────────────────────────────────
        // Task 2.8 — Cập nhật giai đoạn Store
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<string>> UpdateStoreStatusAsync(Guid storeId, UpdateStoreStatusRequest request, Guid adminUserId)
        {
            var store = await _storeRepo.GetByIdAsync(storeId);
            if (store == null)
                return OperationResult<string>.Fail("Store not found");

            // Validate transition
            if (!_validTransitions.TryGetValue(store.Status, out var allowedTargets) ||
                !allowedTargets.Contains(request.ToStatus))
            {
                return OperationResult<string>.Fail(
                    $"Invalid status transition: {store.Status} → {request.ToStatus}. " +
                    $"Allowed: [{string.Join(", ", allowedTargets ?? new HashSet<StoreStatus>())}]");
            }

            var fromStatus = store.Status;

            // Update store status
            store.Status = request.ToStatus;
            store.StatusUpdatedBy = adminUserId;
            store.StatusUpdatedAt = DateTime.UtcNow;
            store.UpdatedAt = DateTime.UtcNow;

            await _storeRepo.UpdateAsync(store);

            // Create new StoreStatusHistory record
            var history = new StoreStatusHistory
            {
                Id = Guid.NewGuid(),
                StoreId = storeId,
                FromStatus = fromStatus,
                ToStatus = request.ToStatus,
                Note = request.Note,
                ChangedBy = adminUserId,
                ChangedAt = DateTime.UtcNow
            };

            await _historyRepo.AddAsync(history);
            await _unitOfWork.SaveChangesAsync();

            // TODO: If → Operational, send email to Franchisee about store handover

            return OperationResult<string>.Ok($"Store status updated: {fromStatus} → {request.ToStatus}");
        }

        // ────────────────────────────────────────────────────────────────
        // Get stores by franchisee ID
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<List<StoreResponse>>> GetStoresByFranchiseeAsync(Guid franchiseeId)
        {
            var stores = await _storeRepo.GetByFranchiseeIdAsync(franchiseeId);

            var response = stores.Select(store => new StoreResponse
            {
                Id = store.Id,
                FranchiseeId = store.FranchiseeId,
                ContractId = store.ContractId,
                Name = store.Name,
                AddressLine = store.AddressLine,
                City = store.City,
                Region = store.Region,
                Area = store.Area,
                Phone = store.Phone,
                Email = store.Email,
                Status = store.Status.ToString(),
                CreatedAt = store.CreatedAt
            }).ToList();

            return OperationResult<List<StoreResponse>>.Ok(response);
        }

        // ────────────────────────────────────────────────────────────────
        // Count operational stores for a franchisee
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<StoreCountResponse>> CountOperationalStoresByFranchiseeAsync(Guid franchiseeId)
        {
            var count = await _storeRepo.CountOperationalByFranchiseeAsync(franchiseeId);

            return OperationResult<StoreCountResponse>.Ok(new StoreCountResponse { Count = count });
        }

        // ────────────────────────────────────────────────────────────────
        // Validate store ownership by franchisee
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<StoreValidationResponse>> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId)
        {
            var isValid = await _storeRepo.ValidateStoreOwnershipAsync(storeId, franchiseeId);

            var response = new StoreValidationResponse
            {
                IsValid = isValid,
                Message = isValid ? "Store belongs to franchisee" : "Store does not belong to franchisee"
            };

            return OperationResult<StoreValidationResponse>.Ok(response);
        }

        // ────────────────────────────────────────────────────────────────
        // Search all stores for admin with pagination
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<PagedResult<StoreResponse>>> SearchStoresAsync(AdminStoreSearchRequest request)
        {
            var pagedStores = await _storeRepo.SearchStoresAsync(request);

            var items = pagedStores.Items.Select(store => new StoreResponse
            {
                Id = store.Id,
                FranchiseeId = store.FranchiseeId,
                ContractId = store.ContractId,
                Name = store.Name,
                AddressLine = store.AddressLine,
                City = store.City,
                Region = store.Region,
                Area = store.Area,
                Phone = store.Phone,
                Email = store.Email,
                Status = store.Status.ToString(),
                CreatedAt = store.CreatedAt
            }).ToList();

            var result = new PagedResult<StoreResponse>
            {
                Items = items,
                TotalCount = pagedStores.TotalCount,
                Page = pagedStores.Page,
                PageSize = pagedStores.PageSize
            };

            return OperationResult<PagedResult<StoreResponse>>.Ok(result);
        }

        // ────────────────────────────────────────────────────────────────
        // Get store by ID for admin
        // ────────────────────────────────────────────────────────────────
        public async Task<OperationResult<StoreResponse>> GetStoreByIdAsync(Guid storeId)
        {
            var store = await _storeRepo.GetByIdAsync(storeId);
            if (store == null)
            {
                return OperationResult<StoreResponse>.Fail("Store not found");
            }

            var response = new StoreResponse
            {
                Id = store.Id,
                FranchiseeId = store.FranchiseeId,
                ContractId = store.ContractId,
                Name = store.Name,
                AddressLine = store.AddressLine,
                City = store.City,
                Region = store.Region,
                Area = store.Area,
                Phone = store.Phone,
                Email = store.Email,
                Status = store.Status.ToString(),
                CreatedAt = store.CreatedAt
            };

            return OperationResult<StoreResponse>.Ok(response);
        }
    }
}
