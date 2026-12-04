namespace PartManagement.Application.Contracts.Inventory.StockLevel.Queries
{
    public interface IStockLevelQuery
    {
        List<StockAlertDto> GetAlerts(StockAlertQueryModel query);
    }
}
