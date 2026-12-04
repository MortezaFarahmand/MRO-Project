using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.AdjustmentAgg
{
    public interface IStockAdjustmentRepository : IRepository<long, StockAdjustment>
    {
        StockAdjustment GetWithLines(long id);
        List<StockAdjustment> Search(long? storeId, StockAdjustmentStatus? status);
        StockAdjustment GetLatestDraft(long storeId);
    }
}
