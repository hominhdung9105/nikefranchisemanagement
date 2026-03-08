using Inventory.Domain.Enums;

namespace Inventory.Application.DTOs
{
    public class UpdateStoreStatusRequest
    {
        /// <summary>
        /// Target status. Valid transitions:
        /// Construction → Finishing → Inspection → Operational
        /// Operational ↔ Suspended
        /// Operational/Suspended → Closed
        /// </summary>
        public StoreStatus ToStatus { get; set; }
        public string? Note { get; set; }
    }
}
