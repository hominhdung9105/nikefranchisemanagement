namespace Franchise.Application.Features.Common.Dtos
{
    public class InspectorDashboardResponse
    {
        public int TotalAssignedStores { get; set; }
        public int StoresInConstruction { get; set; }
        public int StoresAwaitingInspection { get; set; }
        public int OperationalStores { get; set; }
        public int TotalProgressUpdates { get; set; }
        public List<InspectorAssignedStoreItem> AssignedStores { get; set; } = new();
    }

    public class InspectorAssignedStoreItem
    {
        public Guid StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ProgressUpdates { get; set; }
    }
}
