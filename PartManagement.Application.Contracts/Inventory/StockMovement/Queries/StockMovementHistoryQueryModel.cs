namespace PartManagement.Application.Contracts.Inventory.StockMovement.Queries
{
    public class StockMovementHistoryQueryModel
    {
        public long? InventoryItemId { get; set; }
        public long? StoreId { get; set; }
        public int Take { get; set; } = 100;
    }
}