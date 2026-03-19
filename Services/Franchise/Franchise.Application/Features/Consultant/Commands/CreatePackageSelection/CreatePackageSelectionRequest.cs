using System.ComponentModel.DataAnnotations;

namespace Franchise.Application.Features.Consultant.Commands.CreatePackageSelection;
{
    public class CreatePackageSelectionRequest
    {
        [Required]
        public Guid PackageId { get; set; }

        [Range(5, 20, ErrorMessage = "ProposedRoyaltyRate must be between 5 and 20")]
        public decimal ProposedRoyaltyRate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ProposedDurationMonths must be greater than 0")]
        public int ProposedDurationMonths { get; set; }

        public string? Notes { get; set; }
    }
}
