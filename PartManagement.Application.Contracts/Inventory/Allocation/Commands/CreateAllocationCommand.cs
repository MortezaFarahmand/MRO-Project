namespace PartManagement.Application.Contracts.Inventory.Allocation.Commands
{
    public class CreateAllocationCommand
    {
        public long StoreId { get; set; }
        public long? WorkOrderId { get; set; }
        public long? AircraftId { get; set; }
        public string? Note { get; set; }
        public List<AllocationLineInput> Lines { get; set; } = new List<AllocationLineInput>();
    }
}