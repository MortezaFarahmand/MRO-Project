using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.TransferAgg;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;
namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class StockTransferRepository : RepositoryBase<long, StockTransfer>, IStockTransferRepository
    {
        private readonly PartContext _context;

        public StockTransferRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public StockTransfer GetWithLines(long id)
        {
            return _context.StockTransfers
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<StockTransfer> Search(
            long? fromStoreId,
            long? toStoreId,
            StockTransferStatus? status)
        {
            var q = _context.StockTransfers
                .Include(x => x.Lines)
                .AsQueryable();

            if (fromStoreId.HasValue)
                q = q.Where(x => x.FromStoreId == fromStoreId.Value);

            if (toStoreId.HasValue)
                q = q.Where(x => x.ToStoreId == toStoreId.Value);

            if (status.HasValue)
                q = q.Where(x => x.Status == status.Value);

            return q.OrderBy(x => x.Id).Take(200).ToList();
        }

    }
}