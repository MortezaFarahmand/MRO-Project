using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class StockAdjustmentRepository : RepositoryBase<long, StockAdjustment>, IStockAdjustmentRepository
    {
        private readonly PartContext _context;

        public StockAdjustmentRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public StockAdjustment GetWithLines(long id)
        {
            return _context.StockAdjustments
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<StockAdjustment> Search(long? storeId, StockAdjustmentStatus? status)
        {
            var q = _context.StockAdjustments
                .Include(x => x.Lines)
                .AsQueryable();

            if (storeId.HasValue)
                q = q.Where(x => x.StoreId == storeId.Value);

            if (status.HasValue)
                q = q.Where(x => x.Status == status.Value);

            return q.OrderBy(x => x.Id).Take(200).ToList();
        }

        public StockAdjustment GetLatestDraft(long storeId)
        {
            return _context.StockAdjustments
                .Where(x => x.StoreId == storeId && x.Status == StockAdjustmentStatus.Draft)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
        }
    }
}