namespace Franchise.Application.Features.Consultant.Commands.CreateConsultationLog;
{
    public class CreateConsultationLogRequest
    {
        /// <summary>Phone | Email | Meeting</summary>
        public string ContactMethod { get; set; } = null!;

        public string Summary { get; set; } = null!;

        public DateTime? AppointmentDate { get; set; }

        public string? AppointmentLocation { get; set; }

        public string? NextAction { get; set; }
    }
}

