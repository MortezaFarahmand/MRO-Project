namespace PartManagement.Application.Contracts.Inventory.Allocation.DTOs
{
    public class AllocationLineDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public decimal Quantity { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
    }
}