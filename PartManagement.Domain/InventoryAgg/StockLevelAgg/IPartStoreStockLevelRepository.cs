using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.StockLevelAgg
{
    public interface IPartStoreStockLevelRepository : IRepository<long, PartStoreStockLevel>
    {
        PartStoreStockLevel GetByPartAndStore(long partId, long storeId);
        List<PartStoreStockLevel> Search(long? storeId, long? partId, long? organizationId, bool? isActive);
    }
}
