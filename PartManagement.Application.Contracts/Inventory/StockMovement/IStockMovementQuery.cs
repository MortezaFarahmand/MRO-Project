namespace PartManagement.Application.Contracts.Inventory.StockMovement.Queries
{
    public interface IStockMovementQuery
    {
        List<StockMovementHistoryDto> GetMovementsByItem(long inventoryItemId);
        List<StockMovementHistoryDto> GetMovementsByStore(long storeId, int take = 100);
        List<StockMovementHistoryDto> Search(StockMovementHistoryQueryModel query);
    }
}