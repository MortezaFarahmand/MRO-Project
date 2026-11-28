using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;

namespace PartManagement.Domain.InventoryAgg.PutawayAgg
{
    public interface IPutawayRepository : IRepository<long, Putaway>
    {
        Putaway GetWithLines(long id);
        bool ExistsNumber(string number, long organizationId, long? excludeId = null);
    }
}