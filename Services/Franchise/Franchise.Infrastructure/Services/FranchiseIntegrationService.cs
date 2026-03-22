using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Franchise.Application.Interface.Services;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Features.Common.Dtos;
using Shared.Common.Dtos;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;

namespace Franchise.Infrastructure.Services
{
    public class FranchiseIntegrationService : IFranchiseIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FranchiseIntegrationService> _logger;
        private readonly IEventBus _eventBus;
        private readonly IFranchiseeRepository _franchiseeRepo;
        private readonly IFranchiseContractRepository _contractRepo;
        private readonly ISiteInspectionRepository _siteInspectionRepo;

        public FranchiseIntegrationService(
            HttpClient httpClient,
            ILogger<FranchiseIntegrationService> logger,
            IEventBus eventBus,
            IFranchiseeRepository franchiseeRepo,
            IFranchiseContractRepository contractRepo,
            ISiteInspectionRepository siteInspectionRepo)
        {
            _httpClient         = httpClient;
            _logger             = logger;
            _eventBus           = eventBus;
            _franchiseeRepo     = franchiseeRepo;
            _contractRepo       = contractRepo;
            _siteInspectionRepo = siteInspectionRepo;
        }

        // ═══════════════════════════════════════════════════════════════
        // Order Service Calls
        // ═══════════════════════════════════════════════════════════════

        public async Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, string period)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/orders/franchisee/{franchiseeId}/revenue?period={period}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<FranchiseeRevenueResponse>();
                    return result?.TotalRevenue ?? 0;
                }
                _logger.LogWarning("Failed to get franchisee revenue: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Order Service to get franchisee revenue");
            }
            return 0;
        }

        public async Task<List<MonthlyRevenue>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/orders/franchisee/{franchiseeId}/revenue/monthly?monthsBack={monthsBack}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<MonthlyRevenueBreakdownResponse>();
                    return result?.MonthlyRevenues?.Select(m => new MonthlyRevenue 
                    { 
                        Month = m.Month, 
                        Revenue = m.Revenue 
                    }).ToList() ?? new List<MonthlyRevenue>();
                }
                _logger.LogWarning("Failed to get monthly revenue breakdown: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Order Service to get monthly revenue breakdown");
            }
            return new List<MonthlyRevenue>();
        }

        // ═══════════════════════════════════════════════════════════════
        // Inventory Service Calls
        // ═══════════════════════════════════════════════════════════════

        public async Task<int> GetOperationalStoresCountAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/stores/franchisee/{franchiseeId}/count-operational");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<StoreCountOperationResult>();
                    return result?.Data?.Count ?? 0;
                }
                _logger.LogWarning("Failed to get operational stores count: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to get operational stores count");
            }
            return 0;
        }

        public async Task<List<StoreInfoDto>> GetStoresByFranchiseeAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/stores/franchisee/{franchiseeId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<StoresOperationResult>();
                    return result?.Data?.Select(s => new StoreInfoDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Status = s.Status,
                        ManagerUserId = null // Not included in StoreResponse, would need enhancement
                    }).ToList() ?? new List<StoreInfoDto>();
                }
                _logger.LogWarning("Failed to get stores by franchisee: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to get stores");
            }
            return new List<StoreInfoDto>();
        }

        public async Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/stores/{storeId}/validate-ownership?franchiseeId={franchiseeId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ValidationOperationResult>();
                    return result?.Data?.IsValid ?? false;
                }
                _logger.LogWarning("Failed to validate store ownership: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to validate store ownership");
            }
            return false;
        }

        public async Task<bool> IsStoreOperationalAsync(Guid storeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/stores/franchisee/{Guid.Empty}"); // Need specific endpoint
                // For now, we get store by ID and check status
                var storeResponse = await _httpClient.GetAsync($"/api/admin/stores/{storeId}");
                if (storeResponse.IsSuccessStatusCode)
                {
                    var result = await storeResponse.Content.ReadFromJsonAsync<StoreOperationResult>();
                    return result?.Data?.Status?.Equals("Operational", StringComparison.OrdinalIgnoreCase) ?? false;
                }
                _logger.LogWarning("Failed to check if store is operational: {StatusCode}", storeResponse.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to check store status");
            }
            return false;
        }

        // ═══════════════════════════════════════════════════════════════
        // Purchase Order Service Calls
        // ═══════════════════════════════════════════════════════════════

        public async Task<int> GetPendingPurchaseOrdersCountAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/purchase-orders?franchiseeId={franchiseeId}&status=Submitted&page=1&pageSize=1");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<POPagedResult>();
                    return result?.TotalCount ?? 0;
                }
                _logger.LogWarning("Failed to get pending purchase orders count: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling PurchaseOrder Service to get pending POs count");
            }
            return 0;
        }

        public async Task<CreatePurchaseOrderResponseDto?> CreatePurchaseOrderAsync(CreatePORequestDto request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/admin/purchase-orders", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<CreatePurchaseOrderResponseDto>();
                }
                _logger.LogWarning("Failed to create purchase order: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling PurchaseOrder Service to create PO");
            }
            return null;
        }

        public async Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersByFranchiseeAsync(Guid franchiseeId, PurchaseOrderFilterDto filter)
        {
            try
            {
                var queryParams = $"franchiseeId={franchiseeId}&page={filter.Page}&pageSize={filter.PageSize}";
                if (filter.StoreId.HasValue)
                    queryParams += $"&storeId={filter.StoreId}";
                if (!string.IsNullOrEmpty(filter.Status))
                    queryParams += $"&status={filter.Status}";

                var response = await _httpClient.GetAsync($"/api/admin/purchase-orders?{queryParams}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<POPagedResult>();
                    return new PagedResult<PurchaseOrderDto>
                    {
                        Items = result?.Items ?? new List<PurchaseOrderDto>(),
                        TotalCount = result?.TotalCount ?? 0,
                        Page = filter.Page,
                        PageSize = filter.PageSize
                    };
                }
                _logger.LogWarning("Failed to get purchase orders: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling PurchaseOrder Service to get POs");
            }
            return new PagedResult<PurchaseOrderDto>
            {
                Items = new List<PurchaseOrderDto>(),
                TotalCount = 0,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(Guid id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/admin/purchase-orders/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>();
                }
                _logger.LogWarning("Failed to get purchase order by ID: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling PurchaseOrder Service to get PO by ID");
            }
            return null;
        }

        // ═══════════════════════════════════════════════════════════════
        // Product Service Calls
        // ═══════════════════════════════════════════════════════════════

        public async Task<bool> ValidateProductVariantsAsync(List<Guid> variantIds)
        {
            try
            {
                foreach (var variantId in variantIds)
                {
                    var variant = await GetProductVariantDetailsAsync(variantId);
                    if (variant == null || !variant.IsActive)
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating product variants");
                return false;
            }
        }

        public async Task<ProductVariantDetailsDto?> GetProductVariantDetailsAsync(Guid variantId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/productvariant/{variantId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ProductVariantResponse>();
                    if (result != null)
                    {
                        return new ProductVariantDetailsDto
                        {
                            ProductName = result.ProductName ?? string.Empty,
                            SKU = result.Sku ?? string.Empty,
                            CurrentPrice = result.CurrentPrice,
                            IsActive = result.IsActive
                        };
                    }
                }
                _logger.LogWarning("Failed to get product variant details: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Product Service to get variant details");
            }
            return null;
        }

        // ═══════════════════════════════════════════════════════════════
        // IAM Service Calls
        // ═══════════════════════════════════════════════════════════════



        public async Task<List<StaffInfoDto>> GetStaffByStoresAsync(List<Guid> storeIds, string? role)
        {
            try
            {
                var requestBody = new { StoreIds = storeIds, Role = role };
                var response = await _httpClient.PostAsJsonAsync("/api/user/staff/by-stores", requestBody);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<StaffUserResponse>>();
                    return result?.Select(s => new StaffInfoDto
                    {
                        UserId = s.UserId,
                        Username = s.Username,
                        Email = s.Email,
                        Status = s.Status,
                        StoreId = s.StoreId,
                        Roles = s.Roles
                    }).ToList() ?? new List<StaffInfoDto>();
                }
                _logger.LogWarning("Failed to get staff by stores: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling IAM Service to get staff");
            }
            return new List<StaffInfoDto>();
        }

        public async Task<bool> CreateUserAccountAsync(CreateStaffAccountDto request)
        {
            try
            {
                var usernameBase = request.Email.Split('@')[0];
                var randomSuffix = new Random().Next(1000, 9999).ToString();
                
                var payload = new
                {
                    Username = $"{usernameBase}{randomSuffix}",
                    Email = request.Email,
                    Password = GenerateTemporaryPassword(),
                    StoreId = request.StoreId,
                    Role = request.Role,
                    Position = request.Role
                };

                var response = await _httpClient.PostAsJsonAsync("/api/user/staff", payload);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Failed to create staff account in IAM: {StatusCode} - {Error}", response.StatusCode, errorContent);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling IAM Service to create staff account");
                return false;
            }
        }

        public async Task<bool> ToggleUserStatusAsync(Guid userId, bool activate)
        {
            try
            {
                var endpoint = activate ? $"/api/user/{userId}/activate" : $"/api/user/{userId}/deactivate";
                var response = await _httpClient.PostAsync(endpoint, null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling IAM Service to toggle user status");
                return false;
            }
        }

        public async Task<bool> UpdateUserAccountAsync(Guid userId, UpdateStaffAccountDto request)
        {
            try
            {
                var payload = new
                {
                    Email = request.Email,
                    StoreId = request.StoreId,
                    Role = request.Role
                };

                var response = await _httpClient.PutAsJsonAsync($"/api/user/staff/{userId}", payload);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Failed to update staff account in IAM: {StatusCode} - {Error}", response.StatusCode, errorContent);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling IAM Service to update staff account");
                return false;
            }
        }

        public async Task ProvisionFranchiseeAccountAsync(Guid franchiseeId, Guid contractId)
        {
            try
            {
                var franchisee = await _franchiseeRepo.GetFranchiseeByIdAsync(franchiseeId);
                if (franchisee == null)
                {
                    _logger.LogError(
                        "ProvisionFranchiseeAccount: Franchisee {FranchiseeId} not found — cannot publish event.",
                        franchiseeId);
                    return;
                }

                var contract = await _contractRepo.GetContractByIdAsync(contractId);
                if (contract == null)
                {
                    _logger.LogError(
                        "ProvisionFranchiseeAccount: Contract {ContractId} not found — cannot publish event.",
                        contractId);
                    return;
                }

                var inspection = await _siteInspectionRepo.GetByApplicationIdAsync(franchisee.ApplicationId);
                if (inspection == null)
                {
                    _logger.LogError(
                        "ProvisionFranchiseeAccount: SiteInspection for Application {ApplicationId} not found — cannot publish store creation event.",
                        franchisee.ApplicationId);
                    return;
                }

                var integrationEvent = new FranchiseContractSignedIntegrationEvent
                {
                    ContractId      = contractId,
                    FranchiseeId    = franchiseeId,
                    FranchiseeName  = franchisee.FullName,
                    FranchiseeEmail = franchisee.Email,
                    PhoneNumber     = franchisee.PhoneNumber,
                    NationalId      = franchisee.NationalId,
                    SignedAtUtc     = DateTime.UtcNow
                };

                await _eventBus.PublishAsync(integrationEvent);

                _logger.LogInformation(
                    "Published FranchiseContractSignedIntegrationEvent for FranchiseeId={FranchiseeId}, ContractId={ContractId}",
                    franchiseeId, contractId);

                // Publish store creation event
                var storeEvent = new FranchiseStoreCreationRequestedIntegrationEvent
                {
                    ContractId = contractId,
                    FranchiseeId = franchiseeId,
                    FranchiseeName = franchisee.FullName,
                    Region = contract.Region,
                    AddressLine = inspection.AddressLine,
                    City = inspection.City,
                    Area = inspection.Area,
                    Phone = franchisee.PhoneNumber,
                    Email = franchisee.Email,
                    ContractStartDate = contract.StartDate,
                    ContractEndDate = contract.EndDate
                };

                await _eventBus.PublishAsync(storeEvent);

                _logger.LogInformation(
                    "Published FranchiseStoreCreationRequestedIntegrationEvent for FranchiseeId={FranchiseeId}, ContractId={ContractId}",
                    franchiseeId, contractId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to publish events for FranchiseeId={FranchiseeId}, ContractId={ContractId}",
                    franchiseeId, contractId);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // Helper Methods
        // ═══════════════════════════════════════════════════════════════

        private string GenerateTemporaryPassword()
        {
            // Generate a secure random password
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // ═══════════════════════════════════════════════════════════════
        // Response DTOs for deserialization
        // ═══════════════════════════════════════════════════════════════

        private class FranchiseeRevenueResponse
        {
            public decimal TotalRevenue { get; set; }
            public string Period { get; set; } = string.Empty;
        }

        private class MonthlyRevenueBreakdownResponse
        {
            public List<MonthlyRevenueItem> MonthlyRevenues { get; set; } = new();
        }

        private class MonthlyRevenueItem
        {
            public string Month { get; set; } = string.Empty;
            public decimal Revenue { get; set; }
        }

        private class StoreCountOperationResult
        {
            public StoreCountData? Data { get; set; }
        }

        private class StoreCountData
        {
            public int Count { get; set; }
        }

        private class StoresOperationResult
        {
            public List<StoreResponseData>? Data { get; set; }
        }

        private class StoreResponseData
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        private class ValidationOperationResult
        {
            public ValidationData? Data { get; set; }
        }

        private class ValidationData
        {
            public bool IsValid { get; set; }
        }

        private class StoreOperationResult
        {
            public StoreResponseData? Data { get; set; }
        }

        private class POPagedResult
        {
            public List<PurchaseOrderDto>? Items { get; set; }
            public int TotalCount { get; set; }
        }

        private class ProductVariantResponse
        {
            public string? ProductName { get; set; }
            public string? Sku { get; set; }
            public decimal CurrentPrice { get; set; }
            public bool IsActive { get; set; }
        }

        private class StaffUserResponse
        {
            public Guid UserId { get; set; }
            public string Username { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public Guid StoreId { get; set; }
            public List<string> Roles { get; set; } = new();
        }
    }
}
