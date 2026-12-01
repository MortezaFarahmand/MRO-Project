namespace PartManagement.Application.Contracts.Inventory.Transfer.DTOs
{
    public class TransferLineDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public decimal Quantity { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
    }
}
