namespace PartManagement.Application.Contracts.Inventory.Scrap.Commands
{
    public class ScrapLineInput
    {
        public long InventoryItemId { get; set; }
        public decimal Quantity { get; set; } = 1;
    }
}