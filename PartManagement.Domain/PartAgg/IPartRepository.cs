using _0_Framework.Domain;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PartManagement.Domain.PartAgg
{
    public interface IPartRepository : IRepository<long, Part>
    {
        Part GetByPartNumber(string partNumber);
        bool Exists(string partNumber);
        Part GetWithDetails(long id);
        bool ExistsInScope(
            string partNumber,
            bool isGlobal,
            long? ownerOrganizationId,
            long? excludeId = null);

        List<Part> Search(string partNumber, string? description,
            string? keyword, bool isAdmin, long? organizationId, 
                    bool onlyInactive, int page = 1, int pageSize = 25);

    }
}