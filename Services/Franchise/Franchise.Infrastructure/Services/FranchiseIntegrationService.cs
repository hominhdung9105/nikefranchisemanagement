using System.Net.Http.Json;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Logging;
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
            _httpClient = httpClient;
            _logger = logger;
            _eventBus = eventBus;
            _franchiseeRepo = franchiseeRepo;
            _contractRepo = contractRepo;
            _siteInspectionRepo = siteInspectionRepo;
        }

        public async Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, string period)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/orders/franchisee/{franchiseeId}/revenue?period={period}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<FranchiseeRevenueResponse>();
                    return result?.TotalAmount ?? 0;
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
                var response = await _httpClient.GetAsync($"/api/internal/orders/franchisee/{franchiseeId}/revenue/monthly?monthsBack={monthsBack}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<MonthlyRevenueItem>>();
                    return result?.Select(m => new MonthlyRevenue
                    {
                        Month = $"{m.Year:D4}-{m.Month:D2}",
                        Revenue = m.TotalAmount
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

        public async Task<int> GetOperationalStoresCountAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/franchisee/{franchiseeId}/count-operational");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<StoreCountOperationResult>();
                    return result?.Count ?? 0;
                }

                _logger.LogWarning("Failed to get operational stores count: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to get operational stores count");
            }

            return 0;
        }

        public async Task<Dictionary<Guid, int>> GetOperationalStoresCountMapAsync(IReadOnlyCollection<Guid> franchiseeIds)
        {
            try
            {
                var requestBody = new { FranchiseeIds = franchiseeIds.Distinct().ToList() };
                var response = await _httpClient.PostAsJsonAsync(
                    "/api/internal/stores/franchisees/count-operational",
                    requestBody);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<FranchiseeStoreCountResult>>();
                    return result?.ToDictionary(x => x.FranchiseeId, x => x.Count)
                        ?? new Dictionary<Guid, int>();
                }

                _logger.LogWarning(
                    "Failed to get operational stores count map: {StatusCode}",
                    response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to get operational stores count map");
            }

            return new Dictionary<Guid, int>();
        }

        public async Task<List<StoreInfoDto>> GetStoresByFranchiseeAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/franchisee/{franchiseeId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<StoreResponseData>>();
                    return result?.Select(s => new StoreInfoDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Status = s.Status,
                        Region = s.Region,
                        AssignedInspectorId = s.AssignedInspectorId,
                        CreatedAt = s.CreatedAt,
                        ManagerUserId = null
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

        public async Task<List<StoreInfoDto>> GetStoresByInspectorAsync(Guid inspectorId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/inspector/{inspectorId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<StoreResponseData>>();
                    return result?.Select(s => new StoreInfoDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Status = s.Status,
                        Region = s.Region,
                        AssignedInspectorId = s.AssignedInspectorId,
                        CreatedAt = s.CreatedAt,
                        ManagerUserId = null
                    }).ToList() ?? new List<StoreInfoDto>();
                }

                _logger.LogWarning("Failed to get stores by inspector: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to get inspector stores");
            }

            return new List<StoreInfoDto>();
        }

        public async Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/{storeId}/validate-ownership?franchiseeId={franchiseeId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ValidationData>();
                    return result?.IsValid ?? false;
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
                var response = await _httpClient.GetAsync($"/api/internal/stores/{storeId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<StoreResponseData>();
                    return result?.Status?.Equals("Operational", StringComparison.OrdinalIgnoreCase) ?? false;
                }

                _logger.LogWarning("Failed to check if store is operational: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to check store status");
            }

            return false;
        }

        public async Task<bool> ValidateInspectorStoreAssignmentAsync(Guid storeId, Guid inspectorId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/{storeId}/validate-assignment?inspectorId={inspectorId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ValidationData>();
                    return result?.IsValid ?? false;
                }

                _logger.LogWarning("Failed to validate store assignment: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to validate inspector assignment");
            }

            return false;
        }

        public async Task<bool> AdvanceStoreStageAsync(Guid storeId, Guid changedBy, string? note)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    $"/api/internal/stores/{storeId}/advance-stage",
                    new { ChangedBy = changedBy, Note = note });

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Inventory Service to advance store stage for {StoreId}", storeId);
                return false;
            }
        }

        public async Task<int> GetPendingPurchaseOrdersCountAsync(Guid franchiseeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/purchase-orders/franchisee/{franchiseeId}/count?status=Submitted&page=1&pageSize=1");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<POPagedCountResult>();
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
                    return await response.Content.ReadFromJsonAsync<CreatePurchaseOrderResponseDto>();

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

                var response = await _httpClient.GetAsync($"/api/internal/purchase-orders/franchisee/{franchiseeId}?{queryParams}");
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
                var response = await _httpClient.GetAsync($"/api/internal/purchase-orders/{id}");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>();

                _logger.LogWarning("Failed to get purchase order by ID: {StatusCode}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling PurchaseOrder Service to get PO by ID");
            }

            return null;
        }

        public async Task<bool> ValidateProductVariantsAsync(List<Guid> variantIds)
        {
            if (variantIds.Count == 0)
            {
                return true;
            }

            try
            {
                var response = await _httpClient.GetAsync("/api/internal/product-variants");
                if (response.IsSuccessStatusCode)
                {
                    var activeVariantIds = await response.Content.ReadFromJsonAsync<List<Guid>>();
                    var activeVariantSet = (activeVariantIds ?? new List<Guid>()).ToHashSet();
                    return variantIds.All(activeVariantSet.Contains);
                }

                _logger.LogWarning(
                    "Failed to validate product variants from active variant ids endpoint: {StatusCode}",
                    response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating product variants");
            }

            return false;
        }

        public async Task<ProductVariantDetailsDto?> GetProductVariantDetailsAsync(Guid variantId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/product-variants/{variantId}");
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

        public async Task<List<StaffInfoDto>> GetStaffByStoresAsync(List<Guid> storeIds, string? role)
        {
            try
            {
                var requestBody = new { StoreIds = storeIds, Role = role };
                var response = await _httpClient.PostAsJsonAsync("/api/internal/users/staff/by-stores", requestBody);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<StaffUserResponse>>();
                    return result?.Select(s => new StaffInfoDto
                    {
                        UserId = s.UserId,
                        Username = s.Username,
                        FullName = s.FullName,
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
                    FullName = request.FullName,
                    Email = request.Email,
                    Password = GenerateTemporaryPassword(),
                    StoreId = request.StoreId,
                    Role = request.Role,
                    Position = request.Role
                };

                var response = await _httpClient.PostAsJsonAsync("/api/internal/users/staff", payload);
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
                var endpoint = activate ? $"/api/internal/users/{userId}/activate" : $"/api/internal/users/{userId}/deactivate";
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

                var response = await _httpClient.PutAsJsonAsync($"/api/internal/users/staff/{userId}", payload);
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
                        "ProvisionFranchiseeAccount: Franchisee {FranchiseeId} not found and event cannot be published.",
                        franchiseeId);
                    return;
                }

                var contract = await _contractRepo.GetContractByIdAsync(contractId);
                if (contract == null)
                {
                    _logger.LogError(
                        "ProvisionFranchiseeAccount: Contract {ContractId} not found and event cannot be published.",
                        contractId);
                    return;
                }

                var inspection = await _siteInspectionRepo.GetByApplicationIdAsync(franchisee.ApplicationId);
                if (inspection == null)
                {
                    _logger.LogError(
                        "ProvisionFranchiseeAccount: SiteInspection for Application {ApplicationId} not found and store creation event cannot be published.",
                        franchisee.ApplicationId);
                    return;
                }

                var integrationEvent = new FranchiseContractSignedIntegrationEvent
                {
                    ContractId = contractId,
                    FranchiseeId = franchiseeId,
                    FranchiseeName = franchisee.FullName,
                    FranchiseeEmail = franchisee.Email,
                    PhoneNumber = franchisee.PhoneNumber,
                    NationalId = franchisee.NationalId,
                    SignedAtUtc = DateTime.UtcNow
                };

                await _eventBus.PublishAsync(integrationEvent);

                _logger.LogInformation(
                    "Published FranchiseContractSignedIntegrationEvent for FranchiseeId={FranchiseeId}, ContractId={ContractId}",
                    franchiseeId, contractId);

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

        private string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private class FranchiseeRevenueResponse
        {
            public decimal TotalAmount { get; set; }
        }

        private class MonthlyRevenueItem
        {
            public int Year { get; set; }
            public int Month { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal Revenue => TotalAmount;
        }

        private class StoreCountOperationResult
        {
            public int Count { get; set; }
        }

        private class FranchiseeStoreCountResult
        {
            public Guid FranchiseeId { get; set; }
            public int Count { get; set; }
        }

        private class StoreResponseData
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string? Region { get; set; }
            public Guid? AssignedInspectorId { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        private class ValidationData
        {
            public bool IsValid { get; set; }
        }

        private class POPagedResult
        {
            public List<PurchaseOrderDto>? Items { get; set; }
            public int TotalCount { get; set; }
        }

        private class POPagedCountResult
        {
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
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public Guid StoreId { get; set; }
            public List<string> Roles { get; set; } = new();
        }
    }
}




