using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Franchise.Application.Features.ConstructionProgress.Commands.Dtos
{
    public class CreateConstructionProgressRequest
    {
        [Required]
        public Guid StoreId { get; set; }

        [Required]
        [MaxLength(200)]
        public string StageName { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public IFormFile? Image { get; set; }

        public bool AdvanceStoreStage { get; set; }
    }
}
