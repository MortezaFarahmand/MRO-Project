using System.Collections.Generic;
using System.Linq;
using _0_Framework.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Infrastructure.EFCore.Repository.Inventory
{
    public class IssueRequestRepository : RepositoryBase<long, IssueRequest>, IIssueRequestRepository
    {
        private readonly PartContext _context;

        public IssueRequestRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public IssueRequest GetWithLines(long id)
        {
            return _context.IssueRequests
                .Include(x => x.Lines)
                .FirstOrDefault(x => x.Id == id);
        }

        public List<IssueRequest> Search(long? storeId, IssueRequestStatus? status, long? organizationId)
        {
            var query = _context.IssueRequests.AsQueryable();

            if (storeId.HasValue)
                query = query.Where(x => x.StoreId == storeId.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (organizationId.HasValue)
                query = query.Where(x => x.OrganizationId == organizationId.Value);

            return query.OrderByDescending(x => x.Id).Take(200).ToList();
        }
    }
}