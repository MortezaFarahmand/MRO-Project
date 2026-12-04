using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.AllocationAgg
{
    public interface IStockAllocationRepository : IRepository<long, StockAllocation>
    {
        StockAllocation GetWithLines(long id);
        List<StockAllocation> Search(long? storeId, long? workOrderId, StockAllocationStatus? status);
    }
}