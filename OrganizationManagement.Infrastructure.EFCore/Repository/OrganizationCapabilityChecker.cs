using _0_Framework.Application;
using OrganizationManagement.Domain.OrganizationAgg;

namespace OrganizationManagement.Infrastructure.EFCore.Repository
{
    public class OrganizationCapabilityChecker : IOrganizationCapabilityChecker
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IAuthHelper _authHelper;

        public OrganizationCapabilityChecker(IOrganizationRepository organizationRepository, IAuthHelper authHelper)
        {
            _organizationRepository = organizationRepository;
            _authHelper = authHelper;
        }

        public bool CurrentHas(OrganizationCapability capability)
        {
            if (_authHelper.CurrentAccountIsAdmin())
                return true;

            var organizationId = _authHelper.CurrentAccountOrganizationId();
            if (organizationId == null || organizationId == 0)
                return false;

            var organization = _organizationRepository.Get(organizationId.Value);
            return organization != null && organization.Has(capability);
        }
    }
}
