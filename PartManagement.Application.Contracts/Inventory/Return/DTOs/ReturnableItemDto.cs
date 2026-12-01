namespace PartManagement.Application.Contracts.Inventory.Return.DTOs
{
    public class ReturnableItemDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal Quantity { get; set; }
        public string Status { get; set; }
        public long? StoreId { get; set; }
        public long? AircraftId { get; set; }
    }
}
