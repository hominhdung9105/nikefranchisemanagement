using UserProfile.Domain.Enums;

namespace UserProfile.Application.Dtos
{
    public class UserProfileSearchRequest
    {
        /// <summary>
        /// Search term for full name or phone number
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by user category
        /// </summary>
        public UserCategory? UserCategory { get; set; }

        /// <summary>
        /// Filter by profile status
        /// </summary>
        public ProfileStatus? Status { get; set; }

        /// <summary>
        /// Page number for pagination (default: 1)
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Page size for pagination (default: 20, max: 100)
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
