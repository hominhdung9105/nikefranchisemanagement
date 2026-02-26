using System.ComponentModel.DataAnnotations;
using UserProfile.Domain.Enums;

namespace UserProfile.Application.Dtos
{
    public sealed class UpdateUserProfileRequest
    {
        [Required]
        [MaxLength(200)]
        public required string FullName { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [Required]
        public ProfileStatus Status { get; set; }
    }
}
