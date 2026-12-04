using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.StockCountAgg;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class StockCountRepository : RepositoryBase<long, StockCount>, IStockCountRepository
    {
        private readonly PartContext _context;

        public StockCountRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public StockCount GetWithLines(long id)
        {
            return _context.StockCounts
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public StockCount GetOpenByStore(long storeId)
        {
            return _context.StockCounts
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.StoreId == storeId && x.Status == StockCountStatus.Draft);
        }

        public List<StockCount> Search(long? storeId, StockCountStatus? status)
        {
            var query = _context.StockCounts.AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return query.OrderByDescending(x => x.Id).Take(100).ToList();
        }
    }
}