namespace PartManagement.Application.Contracts.Inventory.Allocation.Commands
{
    public class AllocationLineInput
    {
        public long InventoryItemId { get; set; }
        public decimal Quantity { get; set; } = 1;
    }
}