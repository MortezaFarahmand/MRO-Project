using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums;

namespace PartManagement.Infrastructure.EFCore.Repository
{
    public class StockMovementRepository : RepositoryBase<long, StockMovement>, IStockMovementRepository
    {
        private readonly PartContext _context;

        public StockMovementRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public StockMovement GetByMovementNumber(string movementNumber)
        {
            return _context.StockMovements
                .FirstOrDefault(x => x.MovementNumber == movementNumber);
        }

        public List<StockMovement> GetByPartId(long partId)
        {
            return _context.StockMovements
                .Where(x => x.PartId == partId)
                .OrderBy(x => x.MovementDate)
                .ToList();
        }


        public List<StockMovement> Search(
            string movementNumber,
            long? partId,
            long? storeId,
            StockMovementType? type,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var query = _context.StockMovements.AsQueryable();

            if (!string.IsNullOrWhiteSpace(movementNumber))
                query = query.Where(x => x.MovementNumber.Contains(movementNumber));

            if (partId.HasValue)
                query = query.Where(x => x.PartId == partId.Value);

            if (storeId.HasValue)
                query = query.Where(x => x.FromStoreId == storeId.Value || x.ToStoreId == storeId.Value);

            if (type.HasValue)
                query = query.Where(x => x.MovementType == type.Value);

            if (fromDate.HasValue)
                query = query.Where(x => x.MovementDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.MovementDate <= toDate.Value);

            return query.Include(x => x.Part)
                .OrderBy(x => x.MovementDate)
                .ToList();
        }

        public List<StockMovement> GetByInventoryItemId(long inventoryItemId)
        {
            return _context.StockMovements
                .Where(x => x.InventoryItemId == inventoryItemId)
                .OrderBy(x => x.Id)
                .Take(200)
                .ToList();
        }

        public List<StockMovement> GetByStoreId(long storeId, int take)
        {
            if (take <= 0)
                take = 100;
            if (take > 500)
                take = 500;

            return _context.StockMovements
                .Where(x => x.FromStoreId == storeId)
                .OrderBy(x => x.Id)
                .Take(take)
                .ToList();
        }
    }
}