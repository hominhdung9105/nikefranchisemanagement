namespace Franchise.Application.Features.Public.Commands.CreateApplication
{
    public class CreateFranchiseApplicationRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? BusinessExperience { get; set; }
        public decimal ExpectedCapital { get; set; }
        public string PreferredRegion { get; set; } = string.Empty;
    }
}
