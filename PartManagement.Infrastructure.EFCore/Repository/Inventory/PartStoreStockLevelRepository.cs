using _0_Framework.Infrastructure;
using PartManagement.Domain.InventoryAgg.StockLevelAgg;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class PartStoreStockLevelRepository : RepositoryBase<long, PartStoreStockLevel>, IPartStoreStockLevelRepository
    {
        private readonly PartContext _context;

        public PartStoreStockLevelRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public PartStoreStockLevel GetByPartAndStore(long partId, long storeId)
        {
            return _context.PartStoreStockLevels
                .FirstOrDefault(x => x.PartId == partId && x.StoreId == storeId);
        }

        public List<PartStoreStockLevel> Search(long? storeId, long? partId, long? organizationId, bool? isActive)
        {
            var query = _context.PartStoreStockLevels.AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (partId.HasValue)
                query = query.Where(x => x.PartId == partId.Value);

            if (organizationId.HasValue)
                query = query.Where(x => x.OrganizationId == organizationId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return query.OrderByDescending(x => x.Id).Take(300).ToList();
        }
    }
}
