using System;
using System.Collections.Generic;
using System;

namespace Franchise.Domain.Entities
{
    public class ConstructionProgress
    {
        public Guid Id { get; set; }
        public Guid StoreId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; } 
        public Guid InspectorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
