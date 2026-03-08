namespace Franchise.Application.Dtos
{
    public class FranchiseeStoreResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
    }
}
