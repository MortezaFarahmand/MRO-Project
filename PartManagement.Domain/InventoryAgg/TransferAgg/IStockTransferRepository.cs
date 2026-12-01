using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.TransferAgg
{
    public interface IStockTransferRepository : IRepository<long, StockTransfer>
    {
        StockTransfer GetWithLines(long id);
        List<StockTransfer> Search(long? fromStoreId, long? toStoreId, StockTransferStatus? status);
    }
}