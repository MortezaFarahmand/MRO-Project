namespace PartManagement.Application.Contracts.Inventory.StockLevel.Commands
{
    public class CreatePartStoreStockLevelCommand
    {
        public long PartId { get; set; }
        public long StoreId { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal? MaxQuantity { get; set; }
        public decimal? ReorderQuantity { get; set; }
    }
}
