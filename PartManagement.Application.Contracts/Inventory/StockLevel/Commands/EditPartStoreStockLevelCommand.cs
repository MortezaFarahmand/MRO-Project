namespace PartManagement.Application.Contracts.Inventory.StockLevel.Commands
{
    public class EditPartStoreStockLevelCommand
    {
        public long Id { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal? MaxQuantity { get; set; }
        public decimal? ReorderQuantity { get; set; }
    }
}
