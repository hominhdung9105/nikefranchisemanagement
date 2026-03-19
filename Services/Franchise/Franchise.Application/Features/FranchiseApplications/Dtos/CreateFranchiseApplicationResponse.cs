namespace Franchise.Application.Dtos
{
    public class CreateFranchiseApplicationResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
