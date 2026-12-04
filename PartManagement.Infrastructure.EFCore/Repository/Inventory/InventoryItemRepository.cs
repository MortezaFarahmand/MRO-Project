using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;

namespace PartManagement.Infrastructure.EFCore.Repository
{
    public class InventoryItemRepository : RepositoryBase<long, InventoryItem>, IInventoryItemRepository
    {
        private readonly PartContext _context;

        public InventoryItemRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public InventoryItem GetBySerialNumber(string serialNumber)
        {
            return _context.InventoryItems
                .FirstOrDefault(x => x.SerialNumber == serialNumber.Trim().ToUpper());
        }

        public List<InventoryItem> GetByPartId(long partId)
        {
            return _context.InventoryItems
                .Where(x => x.PartId == partId)
                .OrderBy(x => x.Id)
                .ToList();
        }

        public List<InventoryItem> GetByStoreId(long storeId)
        {
            return _context.InventoryItems
                .Where(x => x.StoreId == storeId)
                .OrderByDescending(x => x.Id)
                .ToList();
        }

        public bool ExistsSerialNumber(string serialNumber)
        {
            return _context.InventoryItems
                .Any(x => x.SerialNumber == serialNumber.Trim().ToUpper());
        }

        public List<InventoryItem> Search(
            long? partId,
            long? storeId,
            string serialNumber,
            string batchNumber,
            InventoryStatus? status)
        {
            var query = _context.InventoryItems
                .Include(x => x.Part)
                .AsQueryable();

            if (partId.HasValue)
                query = query.Where(x => x.PartId == partId.Value);

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (!string.IsNullOrWhiteSpace(serialNumber))
                query = query.Where(x => x.SerialNumber.Contains(serialNumber.Trim().ToUpper()));

            if (!string.IsNullOrWhiteSpace(batchNumber))
                query = query.Where(x => x.BatchNumber.Contains(batchNumber.Trim().ToUpper()));

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return query
                .OrderBy(x => x.Id)
                .ToList();
        }

        public List<InventoryItem> GetPendingPutaway(long? storeId, long? organizationId)
        {
            var q = _context.InventoryItems
                .Include(x => x.Part)
                .Where(x => x.NeedsPutaway && x.Status == InventoryStatus.InStock);

            if (storeId.HasValue)
                q = q.Where(x => x.StoreId == storeId.Value);

            if (organizationId.HasValue)
                q = q.Where(x => x.OwnerOrganizationId == organizationId.Value);

            return q.OrderBy(x => x.Id).Take(200).ToList();
        }

        public InventoryItem GetWithPart(long inventoryItemId)
        {
            return _context.InventoryItems
        .Include(x => x.Part)
            .ThenInclude(p => p.Applicabilities)
        .FirstOrDefault(x => x.Id == inventoryItemId);
        }

        public InventoryItem FindBySerial(string serialNumber, long? organizationId)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                return null;

            var serial = serialNumber.Trim().ToUpperInvariant();
            var query = _context.InventoryItems
                .Include(x => x.Part)
                .Where(x => x.SerialNumber == serial);

            if (organizationId.HasValue)
                query = query.Where(x => x.OwnerOrganizationId == organizationId.Value);

            return query
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
        }

        public List<InventoryItem> FindByPartNumberAndSerial(
            string partNumber,
            string serialNumber,
            long? organizationId)
        {
            var query = _context.InventoryItems
                .Include(x => x.Part)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(partNumber))
            {
                var number = partNumber.Trim();
                query = query.Where(x => x.Part != null && x.Part.PartNumber == number);
            }

            if (!string.IsNullOrWhiteSpace(serialNumber))
            {
                var serial = serialNumber.Trim().ToUpperInvariant();
                query = query.Where(x => x.SerialNumber == serial);
            }

            if (organizationId.HasValue)
                query = query.Where(x => x.OwnerOrganizationId == organizationId.Value);

            return query
                .OrderByDescending(x => x.Id)
                .Take(20)
                .ToList();
        }

        public List<InventoryItem> GetIssuable(long? storeId, long? organizationId)
        {
            var q = _context.InventoryItems
                .Include(x => x.Part)
                .Where(x => x.Status == InventoryStatus.InStock);

            if (storeId.HasValue)
                q = q.Where(x => x.StoreId == storeId.Value);

            if (organizationId.HasValue)
                q = q.Where(x => x.OwnerOrganizationId == organizationId.Value);

            return q.OrderBy(x => x.Id).Take(200).ToList();
        }

        public List<InventoryItem> GetReturnable(long? storeId)
        {
            var statuses = new[]
            {
                InventoryStatus.Issued,
                InventoryStatus.Installed,
                InventoryStatus.OutForRepair,
                InventoryStatus.Allocated
            };

            var q = _context.InventoryItems
                .Include(x => x.Part)
                .Where(x => statuses.Contains(x.Status));

            if (storeId.HasValue)
                q = q.Where(x => x.StoreId == storeId.Value);

            return q.OrderBy(x => x.Id).Take(200).ToList();
        }

        public List<InventoryItem> SearchOnHand(
            long? storeId,
            long? partId,
            string? partNumber,
            string? serialNumber,
            string? batchNumber,
            InventoryStatus? status,
            bool? needsPutaway,
            long? organizationId,
            bool onlyPositiveQuantity)
        {
            var query = _context.InventoryItems
                .Include(x => x.Part)
                .AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (partId.HasValue)
                query = query.Where(x => x.PartId == partId.Value);

            if (!string.IsNullOrWhiteSpace(partNumber))
                query = query.Where(x =>
                    x.Part != null &&
                    x.Part.PartNumber.Contains(partNumber));

            if (!string.IsNullOrWhiteSpace(serialNumber))
                query = query.Where(x =>
                    x.SerialNumber != null &&
                    x.SerialNumber.Contains(serialNumber));

            if (!string.IsNullOrWhiteSpace(batchNumber))
                query = query.Where(x =>
                    x.BatchNumber != null &&
                    x.BatchNumber.Contains(batchNumber));

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (needsPutaway.HasValue)
                query = query.Where(x => x.NeedsPutaway == needsPutaway.Value);

            if (organizationId.HasValue)
                query = query.Where(x => x.OwnerOrganizationId == organizationId.Value);

            if (onlyPositiveQuantity)
                query = query.Where(x => (x.Quantity ?? 0) > 0);

            return query
                .OrderBy(x => x.Id)
                .Take(500)
                .ToList();
        }

        public decimal GetOnHandQuantity(long partId, long storeId)
        {
            return _context.InventoryItems
                .Where(x => x.PartId == partId
                    && x.StoreId == storeId
                    && x.Status == InventoryStatus.InStock)
                .Sum(x => (decimal?)x.Quantity) ?? 0;
        }

        public List<InventoryItem> GetExpiring(long? storeId, long? organizationId, DateTime untilUtc)
        {
            var query = _context.InventoryItems
                .Include(x => x.Part)
                .Where(x => x.ExpireDate != null
                    && x.ExpireDate <= untilUtc
                    && x.Status == InventoryStatus.InStock);

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (organizationId.HasValue)
                query = query.Where(x => x.OwnerOrganizationId == organizationId.Value);

            return query.OrderBy(x => x.ExpireDate).Take(300).ToList();
        }
    }
}