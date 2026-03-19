namespace Franchise.Application.Features.Common.Dtos;
{
    public class FranchiseeStoreResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
    }

    public class StoreFilterDto
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
