
namespace PartManagement.Application.Contracts.Inventory.Putaway.DTOs
{
    public class PutAwayCandidateDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal Quantity { get; set; }
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public long? CurrentZoneId { get; set; }
        public string CurrentZoneName { get; set; }
        public long? ReceiptId { get; set; }
    }
}
