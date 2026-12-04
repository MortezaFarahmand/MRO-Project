
using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.StockCountAgg
{
    public interface IStockCountRepository : IRepository<long, StockCount>
    {
        StockCount GetWithLines(long id);
        StockCount GetOpenByStore(long storeId);
        List<StockCount> Search(long? storeId, StockCountStatus? status);
    }
}