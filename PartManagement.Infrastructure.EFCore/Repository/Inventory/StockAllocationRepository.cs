using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.AllocationAgg;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class StockAllocationRepository : RepositoryBase<long, StockAllocation>, IStockAllocationRepository
    {
        private readonly PartContext _context;

        public StockAllocationRepository(PartContext context) : base(context) 
        {
            _context = context;
        }

        public StockAllocation GetWithLines(long id)
        {
            return _context.StockAllocations
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<StockAllocation> Search(
            long? storeId,
            long? workOrderId,
            StockAllocationStatus? status)
        {
            var query = _context.StockAllocations
                .Include(x => x.Lines)
                .AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (workOrderId.HasValue)
                query = query.Where(x => x.WorkOrderId == workOrderId.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return query
                .OrderByDescending(x => x.Id)
                .Take(200)
                .ToList();
        }

    }
}