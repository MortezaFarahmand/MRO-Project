using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Allocation.DTOs
{
    public class AllocationDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long StoreId { get; set; }
        public long? WorkOrderId { get; set; }
        public long? AircraftId { get; set; }
        public StockAllocationStatus Status { get; set; }
        public string? StatusTitle { get; set; }
        public string? Note { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? ReleasedAt { get; set; }
        public List<AllocationLineDto> Lines { get; set; }
    }
}