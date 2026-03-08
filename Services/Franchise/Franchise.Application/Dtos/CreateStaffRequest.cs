namespace Franchise.Application.Dtos
{
    public class CreateStaffRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Manager" or "Staff"
        public Guid StoreId { get; set; }
    }
}
