namespace Franchise.Application.Dtos
{
    public class ConsultantMyApplicationItemResponse
    {
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? AssignedAt { get; set; }
    }
}
