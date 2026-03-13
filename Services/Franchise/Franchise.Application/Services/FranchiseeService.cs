using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Services
{
    public class FranchiseeService : IFranchiseeService
    {
        private readonly IFranchiseContractRepository _contractRepo;
        private readonly IRoyaltyTransactionRepository _royaltyRepo;
        private readonly IFranchiseIntegrationService _integrationService;

        public FranchiseeService(
            IFranchiseContractRepository contractRepo,
            IRoyaltyTransactionRepository royaltyRepo,
            IFranchiseIntegrationService integrationService)
        {
            _contractRepo = contractRepo;
            _royaltyRepo = royaltyRepo;
            _integrationService = integrationService;
        }

        // ────────────────────────────────────────────
        // Task 3.1 — Franchisee ký hợp đồng số
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> SignContractAsync(Guid contractId, SignContractRequest request, Guid franchiseeId)
        {
            if (string.IsNullOrWhiteSpace(request.SignatureData))
                return ApiResponse<string>.Fail("Signature data is required");

            var contract = await _contractRepo.GetContractByIdAsync(contractId);
            if (contract == null)
                return ApiResponse<string>.Fail("Contract not found");

            //if (contract.ApplicationId != franchiseeId)
            //    return ApiResponse<string>.Fail("Contract does not belong to the current franchisee");

            if (contract.Status != ContractStatus.Sent)
                return ApiResponse<string>.Fail("Contract status is not Sent. Cannot sign.");

            // Update contract with signature data
            await _contractRepo.UpdateContractSignedByFranchiseeAsync(contractId, request.SignatureData);

            // TODO: Notify Admin ký xác nhận

            return ApiResponse<string>.Success("Contract signed successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.2 — Franchisee từ chối hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> RejectContractAsync(Guid contractId, RejectContractRequest request, Guid franchiseeId)
        {
            if (string.IsNullOrWhiteSpace(request.RejectReason))
                return ApiResponse<string>.Fail("Reject reason is required");

            var contract = await _contractRepo.GetContractByIdAsync(contractId);
            if (contract == null)
                return ApiResponse<string>.Fail("Contract not found");

            //if (contract.FranchiseeId != franchiseeId)
            //    return ApiResponse<string>.Fail("Contract does not belong to the current franchisee");

            if (contract.Status != ContractStatus.Sent)
                return ApiResponse<string>.Fail("Contract status is not Sent. Cannot reject.");

            // Update contract status to Rejected and set reject reason
            await _contractRepo.UpdateContractStatusAsync(contractId, ContractStatus.Rejected, request.RejectReason);

            // TODO: Notify Admin

            return ApiResponse<string>.Success("Contract rejected successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.3 — Franchisee Dashboard thống kê
        // ────────────────────────────────────────────
        public async Task<ApiResponse<FranchiseeDashboardResponse>> GetDashboardAsync(Guid franchiseeId)
        {
            var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");

            // Get royalty fee for current month
            var totalRoyaltyFee = await _royaltyRepo.GetRoyaltyByFranchiseeAndPeriodAsync(franchiseeId, currentPeriod);

            // Cross-service calls
            // GrossRevenue: Call Order Service to get total revenue for franchisee's stores this month
            var grossRevenue = await _integrationService.GetFranchiseeRevenueAsync(franchiseeId, currentPeriod);

            // OperationalStoresCount: Call Inventory Service to count stores with Operational status
            var operationalStoresCount = await _integrationService.GetOperationalStoresCountAsync(franchiseeId);

            // PendingPurchaseOrdersCount: Call PurchaseOrder Service to count Submitted POs
            var pendingPurchaseOrdersCount = await _integrationService.GetPendingPurchaseOrdersCountAsync(franchiseeId);

            // RevenueByMonth: Call Order Service to get revenue for last 6 months
            var revenueByMonth = await _integrationService.GetMonthlyRevenueBreakdownAsync(franchiseeId, 6);

            var response = new FranchiseeDashboardResponse
            {
                GrossRevenue = grossRevenue,
                TotalRoyaltyFee = totalRoyaltyFee,
                NetRevenue = grossRevenue - totalRoyaltyFee,
                OperationalStoresCount = operationalStoresCount,
                PendingPurchaseOrdersCount = pendingPurchaseOrdersCount,
                RevenueByMonth = revenueByMonth
            };

            return ApiResponse<FranchiseeDashboardResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Task 3.4 — Franchisee xem danh sách Store của mình
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseeStoreResponse>>> GetStoresAsync(Guid franchiseeId, StoreFilterDto filter)
        {
            var stores = await _integrationService.GetStoresByFranchiseeAsync(franchiseeId);

            IEnumerable<StoreInfoDto> query = stores;

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(s => s.Status.Equals(filter.Status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(s => s.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var projected = query.Select(s => new FranchiseeStoreResponse
            {
                Id = s.Id,
                Name = s.Name,
                Status = s.Status,
                ManagerName = "N/A"
            });

            var paged = ApplyPagination(projected, filter.Page, filter.PageSize);
            return ApiResponse<PagedResult<FranchiseeStoreResponse>>.Success(paged);
        }

        // ────────────────────────────────────────────
        // Task 3.5 — Franchisee tạo tài khoản Manager / Staff
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> CreateStaffAsync(CreateStaffRequest request, Guid franchiseeId)
        {
            // Validate role
            if (request.Role != "Manager" && request.Role != "Staff")
                return ApiResponse<string>.Fail("Role must be either 'Manager' or 'Staff'");

            // Cross-service call to Inventory Service to validate storeId belongs to franchiseeId
            var isOwner = await _integrationService.ValidateStoreOwnershipAsync(request.StoreId, franchiseeId);
            if (!isOwner)
                return ApiResponse<string>.Fail("storeId does not belong to the current franchisee");

            // Cross-service call to Inventory Service to validate store status = Operational
            var isOperational = await _integrationService.IsStoreOperationalAsync(request.StoreId);
            if (!isOperational)
                return ApiResponse<string>.Fail("Store is not Operational");

            // Cross-service call to IAM Service to create user with staff profile
            var staffAccount = new CreateStaffAccountDto
            {
                FullName = request.FullName,
                Email = request.Email,
                Role = request.Role,
                StoreId = request.StoreId
            };

            var created = await _integrationService.CreateUserAccountAsync(staffAccount);
            if (!created)
                return ApiResponse<string>.Fail("Failed to create staff account");

            // TODO: Generate temporary password and send email

            return ApiResponse<string>.Success("Staff account created successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.6 — Franchisee xem & vô hiệu hóa nhân sự
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseeStaffResponse>>> GetStaffAsync(Guid franchiseeId, StaffFilterDto filter)
        {
            // Get franchisee's stores first
            var stores = await _integrationService.GetStoresByFranchiseeAsync(franchiseeId);
            var storeIds = stores.Select(s => s.Id).ToList();

            if (!storeIds.Any())
            {
                var emptyPaged = ApplyPagination(Enumerable.Empty<FranchiseeStaffResponse>(), filter.Page, filter.PageSize);
                return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Success(emptyPaged);
            }

            // Filter by specific storeId if provided
            if (filter.StoreId.HasValue)
            {
                if (!storeIds.Contains(filter.StoreId.Value))
                    return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Fail("StoreId does not belong to franchisee");
                storeIds = new List<Guid> { filter.StoreId.Value };
            }

            // Cross-service call to IAM Service to get staff by storeIds and filter
            var staffList = await _integrationService.GetStaffByStoresAsync(storeIds, filter.Role);

            var projected = staffList.Select(s => new FranchiseeStaffResponse
            {
                UserId = s.UserId,
                FullName = s.Username,
                Email = s.Email,
                Role = s.Roles.FirstOrDefault() ?? "Staff",
                StoreId = s.StoreId,
                StoreName = stores.FirstOrDefault(st => st.Id == s.StoreId)?.Name ?? "Unknown",
                Status = s.Status
            });

            var paged = ApplyPagination(projected, filter.Page, filter.PageSize);
            return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Success(paged);
        }

        public async Task<ApiResponse<ToggleStaffStatusResponse>> ToggleStaffStatusAsync(Guid userId, Guid franchiseeId)
        {
            // Validate that userId belongs to staff in franchisee's stores (cross-service to IAM)
            var stores = await _integrationService.GetStoresByFranchiseeAsync(franchiseeId);
            var storeIds = stores.Select(s => s.Id).ToList();

            if (!storeIds.Any())
                return ApiResponse<ToggleStaffStatusResponse>.Fail("No stores found for franchisee");

            var staffList = await _integrationService.GetStaffByStoresAsync(storeIds, null);
            var staff = staffList.FirstOrDefault(s => s.UserId == userId);

            if (staff == null)
                return ApiResponse<ToggleStaffStatusResponse>.Fail("User does not belong to franchisee's staff");

            // Check if userId is the franchisee himself (cannot deactivate self)
            // Note: This check assumes franchiseeId is different from staff userId
            if (userId == franchiseeId)
                return ApiResponse<ToggleStaffStatusResponse>.Fail("Cannot deactivate yourself");

            // Cross-service call to IAM Service to toggle user status
            var activate = staff.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase);
            var success = await _integrationService.ToggleUserStatusAsync(userId, activate);

            if (!success)
                return ApiResponse<ToggleStaffStatusResponse>.Fail("Failed to toggle user status");

            var response = new ToggleStaffStatusResponse
            {
                UserId = userId,
                NewStatus = activate ? "Active" : "Inactive"
            };

            return ApiResponse<ToggleStaffStatusResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Task 3.7 — Franchisee tạo Purchase Order
        // ────────────────────────────────────────────
        public async Task<ApiResponse<CreatePurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, Guid franchiseeId)
        {
            // Validate items
            if (request.Items == null || !request.Items.Any())
                return ApiResponse<CreatePurchaseOrderResponse>.Fail("Items cannot be empty");

            foreach (var item in request.Items)
            {
                if (item.RequestedQuantity <= 0)
                    return ApiResponse<CreatePurchaseOrderResponse>.Fail("Requested quantity must be greater than 0");
            }

            // Cross-service call to Inventory Service to validate storeId belongs to franchiseeId
            // var isOwner = await _integrationService.ValidateStoreOwnershipAsync(request.StoreId, franchiseeId);
            // if (!isOwner)
            //     return ApiResponse<CreatePurchaseOrderResponse>.Fail("storeId does not belong to the current franchisee");

            // Cross-service call to Inventory Service to validate store status = Operational
            // var isOperational = await _integrationService.IsStoreOperationalAsync(request.StoreId);
            // if (!isOperational)
            //     return ApiResponse<CreatePurchaseOrderResponse>.Fail("Store is not Operational");

            // Cross-service call to Product Service to validate product variants exist and are active
            // var variantIds = request.Items.Select(i => i.ProductVariantId).ToList();
            // var areVariantsValid = await _integrationService.ValidateProductVariantsAsync(variantIds);
            // if (!areVariantsValid)
            //     return ApiResponse<CreatePurchaseOrderResponse>.Fail("One or more product variants not found or not active");

            // Snapshot ProductName, SKU, UnitPrice for each item
            var poItems = new List<POItemDto>();
            decimal totalAmount = 0;

            foreach (var item in request.Items)
            {
                // var variantDetails = await _integrationService.GetProductVariantDetailsAsync(item.ProductVariantId);
                // if (variantDetails == null || !variantDetails.IsActive)
                //     return ApiResponse<CreatePurchaseOrderResponse>.Fail($"Product variant {item.ProductVariantId} not found or not active");

                // Tạm thời dùng mock data cho testing
                var variantDetails = new
                {
                    ProductName = "Nike Air Max Test",
                    SKU = "NAM-TEST-001",
                    CurrentPrice = 150.00m,
                    IsActive = true
                };

                var poItem = new POItemDto
                {
                    ProductVariantId = item.ProductVariantId,
                    RequestedQuantity = item.RequestedQuantity,
                    ProductName = variantDetails.ProductName,
                    SKU = variantDetails.SKU,
                    UnitPrice = variantDetails.CurrentPrice
                };
                poItems.Add(poItem);
                totalAmount += variantDetails.CurrentPrice * item.RequestedQuantity;
            }

            // Cross-service call to PurchaseOrder Service to create PO with Status = Submitted
            var createRequest = new CreatePORequestDto
            {
                FranchiseeId = franchiseeId,
                StoreId = request.StoreId,
                Note = request.Note,
                Items = poItems
            };

            // var createdPO = await _integrationService.CreatePurchaseOrderAsync(createRequest);
            // if (createdPO == null)
            //     return ApiResponse<CreatePurchaseOrderResponse>.Fail("Failed to create purchase order");

            // Mock response for testing
            var createdPO = new
            {
                Id = Guid.NewGuid(),
                Code = "PO-" + DateTime.Now.ToString("yyMMdd-HHmm"),
                TotalAmount = totalAmount,
                Status = "Submitted"
            };

            // TODO: Notify Admin

            var response = new CreatePurchaseOrderResponse
            {
                Id = createdPO.Id,
                Code = createdPO.Code,
                TotalAmount = createdPO.TotalAmount,
                Status = createdPO.Status
            };

            return ApiResponse<CreatePurchaseOrderResponse>.Success(response, "Purchase order created successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.8 — Franchisee xem Purchase Order
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>> GetPurchaseOrdersAsync(Guid franchiseeId, PurchaseOrderFilterDto filter)
        {
            // Cross-service call to PurchaseOrder Service to get POs by franchiseeId and filter
            var result = await _integrationService.GetPurchaseOrdersByFranchiseeAsync(franchiseeId, filter);

            var response = new PagedResult<FranchiseePurchaseOrderResponse>
            {
                Items = result.Items.Select(po => new FranchiseePurchaseOrderResponse
                {
                    Id = po.Id,
                    Code = po.Code,
                    StoreId = po.StoreId,
                    StoreName = po.StoreName,
                    Status = po.Status,
                    TotalAmount = po.TotalAmount,
                    CreatedAt = po.CreatedAt,
                    Items = po.Items.Select(i => new FranchiseePurchaseOrderItemResponse
                    {
                        ProductId = i.ProductVariantId,
                        ProductName = i.ProductName,
                        Quantity = i.RequestedQuantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = i.RequestedQuantity * i.UnitPrice
                    }).ToList()
                }).ToList(),
                TotalCount = result.TotalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            return ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>.Success(response);
        }

        public async Task<ApiResponse<FranchiseePurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid id, Guid franchiseeId)
        {
            // Cross-service call to PurchaseOrder Service to get PO by id
            var po = await _integrationService.GetPurchaseOrderByIdAsync(id);
            if (po == null)
                return ApiResponse<FranchiseePurchaseOrderResponse>.Fail("Purchase order not found");

            // Validate that PO belongs to franchisee's stores
            var stores = await _integrationService.GetStoresByFranchiseeAsync(franchiseeId);
            var storeIds = stores.Select(s => s.Id).ToList();

            if (!storeIds.Contains(po.StoreId))
                return ApiResponse<FranchiseePurchaseOrderResponse>.Fail("Purchase order not found or does not belong to current franchisee");

            var response = new FranchiseePurchaseOrderResponse
            {
                Id = po.Id,
                Code = po.Code,
                StoreId = po.StoreId,
                StoreName = po.StoreName,
                Status = po.Status,
                TotalAmount = po.TotalAmount,
                CreatedAt = po.CreatedAt,
                Items = po.Items.Select(i => new FranchiseePurchaseOrderItemResponse
                {
                    ProductId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    Quantity = i.RequestedQuantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.RequestedQuantity * i.UnitPrice
                }).ToList()
            };

            return ApiResponse<FranchiseePurchaseOrderResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Task 3.9 — Franchisee xem hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseeContractResponse>>> GetContractsAsync(Guid franchiseeId, ContractFilterDto filter)
        {
            var contracts = await _contractRepo.GetContractsByFranchiseeIdAsync(franchiseeId);

            IEnumerable<FranchiseContract> query = contracts;

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(c => c.Status.ToString().Equals(filter.Status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(c => c.Code.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var projected = query.Select(contract => new FranchiseeContractResponse
            {
                Id = contract.Id,
                Code = contract.Code,
                PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
                RoyaltyRate = contract.RoyaltyRate,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status.ToString()
            });

            var paged = ApplyPagination(projected, filter.Page, filter.PageSize);
            return ApiResponse<PagedResult<FranchiseeContractResponse>>.Success(paged);
        }

        public async Task<ApiResponse<FranchiseeContractResponse>> GetContractByIdAsync(Guid id, Guid franchiseeId)
        {
            var contract = await _contractRepo.GetContractByIdAsync(id);
            if (contract == null)
                return ApiResponse<FranchiseeContractResponse>.Fail("Contract not found");

            //if (contract.FranchiseeId != franchiseeId)
            //    return ApiResponse<FranchiseeContractResponse>.Fail("Contract does not belong to current franchisee");

            // TODO: Get PackageName from PackageSelection
            var packageName = await GetPackageNameFromContractAsync(contract.Id);

            var response = new FranchiseeContractResponse
            {
                Id = contract.Id,
                Code = contract.Code,
                PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
                RoyaltyRate = contract.RoyaltyRate,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status.ToString()
            };

            return ApiResponse<FranchiseeContractResponse>.Success(response);
        }

        public async Task<ApiResponse<string>> GetContractFileUrlByIdAsync(Guid id)
        {
            var contract = await _contractRepo.GetContractByIdAsync(id);
            if (contract == null)
                return ApiResponse<string>.Fail("Contract not found");

            if (string.IsNullOrWhiteSpace(contract.ContractFileUrl))
                return ApiResponse<string>.Fail("Contract file url not found");

            return ApiResponse<string>.Success(contract.ContractFileUrl);
        }

        private async Task<string> GetPackageNameFromContractAsync(Guid contractId)
        {
            // TODO: Implement proper package name retrieval
            // For now, return a default package name based on contract
            return "Standard Package";
        }

        private static PagedResult<T> ApplyPagination<T>(IEnumerable<T> source, int page, int pageSize)
        {
            var normalizedPage = page <= 0 ? 1 : page;
            var normalizedPageSize = pageSize <= 0 ? 20 : pageSize;

            var totalCount = source.Count();
            var items = source
                .Skip((normalizedPage - 1) * normalizedPageSize)
                .Take(normalizedPageSize)
                .ToList();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                Page = normalizedPage,
                PageSize = normalizedPageSize
            };
        }
    }
}
