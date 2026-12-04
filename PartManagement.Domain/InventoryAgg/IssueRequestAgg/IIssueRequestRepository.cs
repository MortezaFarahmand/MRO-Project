using _0_Framework.Domain;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Domain.InventoryAgg.IssueRequestAgg
{
    public interface IIssueRequestRepository : IRepository<long, IssueRequest>
    {
        IssueRequest GetWithLines(long id);
        List<IssueRequest> Search(long? storeId, IssueRequestStatus? status, long? organizationId);
    }
}