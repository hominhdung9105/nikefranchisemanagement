namespace Franchise.Domain.Entities
{
    public class ConsultationLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }

        // Cross-service reference to IAM.Users (Consultant)
        public Guid ConsultantId { get; set; }

        /// <summary>Phone | Email | Meeting</summary>
        public string ContactMethod { get; set; } = null!;

        public string Summary { get; set; } = null!;
        public DateTime? AppointmentDate { get; set; }
        public string? AppointmentLocation { get; set; }
        public string? NextAction { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public FranchiseApplication Application { get; set; } = null!;
    }
}
