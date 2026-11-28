using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class ReceiptRepository : RepositoryBase<long, Receipt>, IReceiptRepository
    {
        private readonly PartContext _context;

        public ReceiptRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public void Create(Receipt entity) => _context.Receipts.Add(entity);

        public Receipt Get(long id) =>
            _context.Receipts.FirstOrDefault(x => x.Id == id);

        public Receipt GetWithLines(long id) =>
            _context.Receipts
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);

        // اگر navigation field است:
        // .Include("_lines")

        public bool ExistsNumber(string number, long organizationId, long? excludeId = null)
        {
            var n = number.Trim().ToUpperInvariant();
            var q = _context.Receipts.Where(x =>
                x.OrganizationId == organizationId &&
                x.Number == n);

            if (excludeId.HasValue)
                q = q.Where(x => x.Id != excludeId.Value);

            return q.Any();
        }

        public List<Receipt> Search(
            long? organizationId,
            long? storeId,
            ReceiptStatus? status,
            string number)
        {
            var q = _context.Receipts.Include(x => x.Lines).AsQueryable();

            if (organizationId.HasValue)
                q = q.Where(x => x.OrganizationId == organizationId);

            if (storeId.HasValue)
                q = q.Where(x => x.StoreId == storeId);

            if (status.HasValue)
                q = q.Where(x => x.Status == status);

            if (!string.IsNullOrWhiteSpace(number))
            {
                var n = number.Trim().ToUpperInvariant();
                q = q.Where(x => x.Number.Contains(n));
            }

            return q.OrderByDescending(x => x.Id).Take(200).ToList();
        }

    }
}