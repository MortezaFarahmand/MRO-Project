using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;

namespace PartManagement.Domain.InventoryAgg.ReceiptAgg
{
    public interface IReceiptRepository : IRepository<long, Receipt>
    {
        Receipt GetWithLines(long id);
        bool ExistsNumber(string number, long organizationId, long? excludeId = null);
        List<Receipt> Search(
            long? organizationId,
            long? storeId,
            ReceiptStatus? status,
            string number);

    }
}