using _0_Framework.Application;
using _01_MROQuery.Contracts.Organization;
using Microsoft.EntityFrameworkCore;
using OrganizationManagement.Infrastructure.EFCore;

namespace _01_MROQuery.Query
{
    public class OrganizationQuery : IOrganizationQuery
    {
        private readonly OrganizationContext _context;
        private readonly IAuthHelper _authHelper;

        public OrganizationQuery(OrganizationContext context, IAuthHelper authHelper)
        {
            _context = context;
            _authHelper = authHelper;
        }

        public List<OrganizationQueryModel> GetAllowedOrganizations(long organizationId = 0)
        {
            var all = _context.Organizations
                .Select(x => new OrganizationQueryModel
                {
                    Id = x.Id,
                    NameEn = x.NameEn,
                    NameFa = x.NameFa
                })
                .ToList();

            // ادمین سیستم → همه سازمان‌ها
            if (_authHelper.CurrentAccountIsAdmin())
                return all;

            // کاربر عادی → فقط سازمان خودش
            var currentOrgId = _authHelper.CurrentAccountOrganizationId();

            // اگر از Auth چیزی نیامد، از پارامتر ورودی استفاده کن
            var filterId = currentOrgId.HasValue && currentOrgId.Value > 0
                ? currentOrgId.Value
                : organizationId;

            if (filterId <= 0)
                return new List<OrganizationQueryModel>();

            return all.Where(x => x.Id == filterId).ToList();
        }

        public string GetNameEn(long organizationId)
        {
            return _context.Organizations
                .Where(x => x.Id == organizationId)
                .Select(x => x.NameEn)
                .FirstOrDefault();
        }

        public string GetNameFa(long organizationId)
        {
            return _context.Organizations
                .Where(x => x.Id == organizationId)
                .Select(x => x.NameFa)
                .FirstOrDefault();
        }

        public Dictionary<long, string> GetNames(List<long> organizationIds)
        {
            if (organizationIds == null || !organizationIds.Any())
                return new Dictionary<long, string>();

            return _context.Organizations
                .Where(x => organizationIds.Contains(x.Id))
                .Select(x => new { x.Id, x.NameEn })
                .ToDictionary(x => x.Id, x => x.NameEn);
        }
    }
}