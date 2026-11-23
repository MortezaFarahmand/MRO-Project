using _0_Framework.Infrastructure;
using Azure;
using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.PartAgg;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PartManagement.Infrastructure.EFCore.Repository
{
    public class PartRepository : RepositoryBase<long, Part>, IPartRepository
    {
        private readonly PartContext _context;

        public PartRepository(PartContext context) : base(context)
        {
            _context = context;
        }

        public Part GetByPartNumber(string partNumber)
        {
            return _context.Parts
                .FirstOrDefault(x => x.PartNumber == partNumber);
        }

        public bool Exists(string partNumber)
        {
            return _context.Parts
                .Any(x => x.PartNumber == partNumber);
        }

        // برای بارگذاری کامل با روابط (در صورت نیاز)
        public Part GetWithDetails(long id)
        {
            return _context.Parts
                .Include(x => x.Manufacturers)
                .Include(x => x.Organizations)
                .Include(x => x.Children)
                .Include(x => x.Applicabilities)
                .FirstOrDefault(x => x.Id == id);
        }

        public bool ExistsInScope(
            string partNumber,
            bool isGlobal,
            long? ownerOrganizationId,
            long? excludeId = null)
            {
                if (string.IsNullOrWhiteSpace(partNumber))
                    return false;

                partNumber = partNumber.Trim().ToUpper();

                var q = _context.Parts.AsQueryable();

                if (excludeId.HasValue)
                    q = q.Where(x => x.Id != excludeId.Value);

                if (isGlobal)
                    return q.Any(x => x.PartNumber == partNumber && x.IsGlobal);

                return q.Any(x =>
                    x.PartNumber == partNumber &&
                    !x.IsGlobal &&
                    x.OwnerOrganizationId == ownerOrganizationId);
            }

        public List<Part> Search(
            string partNumber,
            string description,
            string keyword,
            bool isAdmin,
            long? organizationId,
            bool onlyInactive,
            int page = 1,
            int pageSize = 25)
            {

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 25;
            if (pageSize > 200) pageSize = 200;

            var q = _context.Parts.AsQueryable();

            if (!isAdmin)
            {
                // کاربر عادی
                q = q.Where(x =>
                    x.IsGlobal ||
                    x.OwnerOrganizationId == organizationId);
            }
            else if (organizationId.HasValue)
            {
                // ادمین با فیلتر سازمان:
                // قطعات آن سازمان + گلوبال‌ها (معمولاً مطلوب‌تر است)
                q = q.Where(x =>
                    x.IsGlobal ||
                    x.OwnerOrganizationId == organizationId);

                // اگر فقط قطعات همان سازمان بدون گلوبال می‌خواهی:
                //q = q.Where(x => x.OwnerOrganizationId == organizationId);
            }
            // else ادمین بدون فیلتر → همه

            if (!string.IsNullOrWhiteSpace(partNumber))
            {
                var pn = partNumber.Trim().ToUpper();
                q = q.Where(x => x.PartNumber.Contains(pn));
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                var d = description.Trim();
                q = q.Where(x => x.Description != null && x.Description.Contains(d));
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                q = q.Where(x => x.Keyword != null && x.Keyword.Contains(k));
            }

            if (onlyInactive)
                q = q.Where(x => !x.IsActive);   // فقط غیرفعال
            else
                q = q.Where(x => x.IsActive);    // فقط فعال (پیش‌فرض)

            //  صفحه‌بندی بعد از همه فیلترها
            return q.OrderBy(x => x.PartNumber)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
        }
    }
}