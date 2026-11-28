using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using PartManagement.Domain.InventoryAgg.PutawayAgg;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class PutawayRepository : RepositoryBase<long, Putaway>, IPutawayRepository
    {
        private readonly PartContext _context;

        public PutawayRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public Putaway GetWithLines(long id)
        {
            return _context.Putaways
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public bool ExistsNumber(string number, long organizationId, long? excludeId = null)
        {
            var q = _context.Putaways.Where(x =>
                x.OrganizationId == organizationId && x.Number == number);
            if (excludeId.HasValue)
                q = q.Where(x => x.Id != excludeId.Value);
            return q.Any();
        }
    }

}
