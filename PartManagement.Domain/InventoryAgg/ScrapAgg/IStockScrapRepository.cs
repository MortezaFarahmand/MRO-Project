using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.ScrapAgg
{
    public interface IStockScrapRepository : IRepository<long, StockScrap>
    {
        StockScrap GetWithLines(long id);
        List<StockScrap> Search(long? storeId, StockScrapStatus? status);
    }
}