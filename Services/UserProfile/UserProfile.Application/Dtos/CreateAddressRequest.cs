using System.ComponentModel.DataAnnotations;

namespace UserProfile.Application.Dtos
{
    public sealed class CreateAddressRequest
    {
        public Guid UserId { get; set; }

        [MaxLength(50)]
        public string? Label { get; set; }

        [Required]
        [MaxLength(255)]
        public required string AddressLine { get; set; }

        [MaxLength(100)]
        public string? Ward { get; set; }

        [MaxLength(100)]
        public string? District { get; set; }

        [Required]
        [MaxLength(100)]
        public required string City { get; set; }

        [MaxLength(100)]
        public string? Province { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [MaxLength(10)]
        public string Country { get; set; } = "VN";

        public bool IsDefault { get; set; }
    }
}
