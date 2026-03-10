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

        public FranchiseeService(
            IFranchiseContractRepository contractRepo,
            IRoyaltyTransactionRepository royaltyRepo)
        {
            _contractRepo = contractRepo;
            _royaltyRepo = royaltyRepo;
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

            if (contract.FranchiseeId != franchiseeId)
                return ApiResponse<string>.Fail("Contract does not belong to the current franchisee");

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

            if (contract.FranchiseeId != franchiseeId)
                return ApiResponse<string>.Fail("Contract does not belong to the current franchisee");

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

            // TODO: Cross-service calls
            // GrossRevenue: Call Order Service to get total revenue for franchisee's stores this month
            decimal grossRevenue = 0; // Placeholder

            // OperationalStoresCount: Call Inventory Service to count stores with Operational status
            int operationalStoresCount = 0; // Placeholder

            // PendingPurchaseOrdersCount: Call PurchaseOrder Service to count Submitted POs
            int pendingPurchaseOrdersCount = 0; // Placeholder

            // RevenueByMonth: Call Order Service to get revenue for last 6 months
            var revenueByMonth = new List<MonthlyRevenue>();
            for (int i = 5; i >= 0; i--)
            {
                var period = DateTime.UtcNow.AddMonths(-i).ToString("yyyy-MM");
                // TODO: Call Order Service to get revenue for this period
                revenueByMonth.Add(new MonthlyRevenue { Month = period, Revenue = 0 }); // Placeholder
            }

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
        public async Task<ApiResponse<List<FranchiseeStoreResponse>>> GetStoresAsync(Guid franchiseeId)
        {
            // TODO: Cross-service call to Inventory Service to get stores by franchiseeId
            // Should include store status and manager name
            var stores = new List<FranchiseeStoreResponse>(); // Placeholder

            return ApiResponse<List<FranchiseeStoreResponse>>.Success(stores);
        }

        // ────────────────────────────────────────────
        // Task 3.5 — Franchisee tạo tài khoản Manager / Staff
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> CreateStaffAsync(CreateStaffRequest request, Guid franchiseeId)
        {
            // Validate role
            if (request.Role != "Manager" && request.Role != "Staff")
                return ApiResponse<string>.Fail("Role must be either 'Manager' or 'Staff'");

            // TODO: Cross-service call to Inventory Service to validate storeId belongs to franchiseeId
            // If not, return Fail("storeId does not belong to the current franchisee");

            // TODO: Cross-service call to Inventory Service to validate store status = Operational
            // If not, return Fail("Store is not Operational");

            // TODO: Cross-service call to IAM Service to create user with staff profile
            // Generate temporary password and send email

            return ApiResponse<string>.Success("Staff account created successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.6 — Franchisee xem & vô hiệu hóa nhân sự
        // ────────────────────────────────────────────
        public async Task<ApiResponse<List<FranchiseeStaffResponse>>> GetStaffAsync(Guid franchiseeId, StaffFilterDto filter)
        {
            // TODO: Cross-service call to IAM Service to get staff by franchiseeId and filter
            // Should only return staff belonging to franchisee's stores
            var staff = new List<FranchiseeStaffResponse>(); // Placeholder

            return ApiResponse<List<FranchiseeStaffResponse>>.Success(staff);
        }

        public async Task<ApiResponse<ToggleStaffStatusResponse>> ToggleStaffStatusAsync(Guid userId, Guid franchiseeId)
        {
            // TODO: Validate that userId belongs to staff in franchisee's stores (cross-service to IAM)

            // TODO: Check if userId is the franchisee himself (cannot deactivate self)

            // TODO: Cross-service call to IAM Service to toggle user status
            var response = new ToggleStaffStatusResponse
            {
                UserId = userId,
                NewStatus = "Inactive" // Placeholder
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

            // TODO: Cross-service call to Inventory Service to validate storeId belongs to franchiseeId
            // If not, return Fail("storeId does not belong to the current franchisee");

            // TODO: Cross-service call to Inventory Service to validate store status = Operational
            // If not, return Fail("Store is not Operational");

            // TODO: Cross-service call to Product Service to validate product variants exist and are active
            // Snapshot ProductName, SKU, UnitPrice for each item
            // If not found or not active, return Fail("Product variant not found or not active");

            // TODO: Generate PO code: PO-{YYYY}-{SEQ:000} (cross-service to PurchaseOrder Service)

            // TODO: Calculate TotalAmount = sum(UnitPrice × RequestedQuantity)

            // TODO: Cross-service call to PurchaseOrder Service to create PO and items with Status = Submitted

            // TODO: Notify Admin

            var response = new CreatePurchaseOrderResponse
            {
                Id = Guid.NewGuid(), // Placeholder
                Code = "PO-2024-001", // Placeholder
                TotalAmount = 0, // Placeholder
                Status = "Submitted"
            };

            return ApiResponse<CreatePurchaseOrderResponse>.Success(response, "Purchase order created successfully");
        }

        // ────────────────────────────────────────────
        // Task 3.8 — Franchisee xem Purchase Order
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>> GetPurchaseOrdersAsync(Guid franchiseeId, PurchaseOrderFilterDto filter)
        {
            // TODO: Cross-service call to PurchaseOrder Service to get POs by franchiseeId and filter
            // Should only return POs belonging to franchisee's stores
            var pagedResult = new PagedResult<FranchiseePurchaseOrderResponse>
            {
                Items = new List<FranchiseePurchaseOrderResponse>(), // Placeholder
                TotalCount = 0,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            return ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>.Success(pagedResult);
        }

        public async Task<ApiResponse<FranchiseePurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid id, Guid franchiseeId)
        {
            // TODO: Cross-service call to PurchaseOrder Service to get PO by id
            // Validate that PO belongs to franchisee's stores
            // If not found or doesn't belong, return Fail("Purchase order not found or does not belong to current franchisee");

            var response = new FranchiseePurchaseOrderResponse
            {
                Id = id,
                Code = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():D}",
                StoreId = request?.StoreId ?? Guid.Empty,
                StoreName = request != null ? "Store " + request.StoreId.ToString().Substring(0, 8) : "Unknown Store",
                Status = "Submitted",
                TotalAmount = request?.Items?.Sum(i => i.Quantity * (i.UnitPrice ?? 0)) ?? 0,
                CreatedAt = DateTime.UtcNow,
                Items = request?.Items?.Select(i => new FranchiseePurchaseOrderItemResponse
                {
                    ProductId = i.ProductId,
                    ProductName = $"Product {i.ProductId}",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice ?? 0,
                    TotalPrice = i.Quantity * (i.UnitPrice ?? 0)
                }).ToList() ?? new List<FranchiseePurchaseOrderItemResponse>()
            };

            return ApiResponse<FranchiseePurchaseOrderResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Task 3.9 — Franchisee xem hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<List<FranchiseeContractResponse>>> GetContractsAsync(Guid franchiseeId)
        {
            var contracts = await _contractRepo.GetContractsByFranchiseeIdAsync(franchiseeId);

            var response = contracts
                .Select(contract => new FranchiseeContractResponse
                {
                    Id = contract.Id,
                    Code = contract.Code,
                    PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
                    RoyaltyRate = contract.RoyaltyRate,
                    StartDate = contract.StartDate,
                    EndDate = contract.EndDate,
                    Status = contract.Status.ToString()
                })
                .ToList();

            return ApiResponse<List<FranchiseeContractResponse>>.Success(response);
        }

        public async Task<ApiResponse<FranchiseeContractResponse>> GetContractByIdAsync(Guid id, Guid franchiseeId)
        {
            var contract = await _contractRepo.GetContractByIdAsync(id);
            if (contract == null)
                return ApiResponse<FranchiseeContractResponse>.Fail("Contract not found");

            if (contract.FranchiseeId != franchiseeId)
                return ApiResponse<FranchiseeContractResponse>.Fail("Contract does not belong to current franchisee");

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

        private async Task<string> GetPackageNameFromContractAsync(Guid contractId)
        {
            // TODO: Implement proper package name retrieval
            // For now, return a default package name based on contract
            return "Standard Package";
        }
    }
}
