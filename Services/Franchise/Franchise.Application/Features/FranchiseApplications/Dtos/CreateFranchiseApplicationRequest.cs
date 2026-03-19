using System.ComponentModel.DataAnnotations;

namespace Franchise.Application.Dtos
{
    public class CreateFranchiseApplicationRequest
    {
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string NationalId { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? BusinessExperience { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ExpectedCapital { get; set; }

        [Required]
        [MaxLength(200)]
        public string PreferredRegion { get; set; } = string.Empty;
    }
}
