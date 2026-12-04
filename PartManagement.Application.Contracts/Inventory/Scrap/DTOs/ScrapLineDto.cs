namespace PartManagement.Application.Contracts.Inventory.Scrap.DTOs
{
    public class ScrapLineDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public decimal Quantity { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
    }
}
