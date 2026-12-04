namespace PartManagement.Application.Contracts.Inventory.InventoryItem.Queries
{
    public class InventoryItemProfileQueryModel
    {
        public long? InventoryItemId { get; set; }
        public string? SerialNumber { get; set; }
        public string? PartNumber { get; set; }
    }
}
