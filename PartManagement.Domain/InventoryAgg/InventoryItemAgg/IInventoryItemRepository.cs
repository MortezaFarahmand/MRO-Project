using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.InventoryItemAgg
{
    public interface IInventoryItemRepository : IRepository<long, InventoryItem>
    {
        InventoryItem GetBySerialNumber(string serialNumber);
        List<InventoryItem> GetByPartId(long partId);
        List<InventoryItem> GetByStoreId(long storeId);
        List<InventoryItem> Search(long? partId, long? storeId, string serialNumber, string batchNumber, InventoryStatus? status);
        bool ExistsSerialNumber(string serialNumber);
        List<InventoryItem> GetPendingPutaway(long? storeId, long? organizationId);
        InventoryItem GetWithPart(long inventoryItemId);
        InventoryItem FindBySerial(string serialNumber, long? organizationId);
        List<InventoryItem> FindByPartNumberAndSerial(string partNumber, string serialNumber, long? organizationId);
        List<InventoryItem>? GetIssuable(long? storeId, long? orgId);
        List<InventoryItem> GetReturnable(long? storeId);
        List<InventoryItem> SearchOnHand(long? storeId, long? partId, string? partNumber,
            string? serialNumber, string? batchNumber, InventoryStatus? status, bool? needsPutaway,
            long? organizationId, bool onlyPositiveQuantity);
        decimal GetOnHandQuantity(long partId, long storeId);
        List<InventoryItem> GetExpiring(long? storeId, long? organizationId, DateTime untilUtc);
    }
}
