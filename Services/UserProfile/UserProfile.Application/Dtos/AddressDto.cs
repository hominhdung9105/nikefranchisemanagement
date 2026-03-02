namespace UserProfile.Application.Dtos
{
    public sealed class AddressDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Label { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string? Ward { get; set; }
        public string? District { get; set; }
        public string City { get; set; } = string.Empty;
        public string? Province { get; set; }
        public string? PostalCode { get; set; }
        public string Country { get; set; } = "VN";
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
