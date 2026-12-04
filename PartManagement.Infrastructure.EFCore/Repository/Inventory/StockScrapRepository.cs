using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.ScrapAgg;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class StockScrapRepository : RepositoryBase<long, StockScrap>, IStockScrapRepository
    {
        private readonly PartContext _context;

        public StockScrapRepository(PartContext context) : base(context) 
        {
            _context = context;
        }


        public StockScrap GetWithLines(long id)
        {
            return _context.StockScraps
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<StockScrap> Search(long? storeId, StockScrapStatus? status)
        {
            var query = _context.StockScraps
                .Include(x => x.Lines)
                .AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return query
                .OrderBy(x => x.Id)
                .Take(200)
                .ToList();
        }
    }
}