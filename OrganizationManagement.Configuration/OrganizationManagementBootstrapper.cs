using _0_Framework.Application;
using _0_Framework.Infrastructure;
using _01_MROQuery.Contracts.OrganizationGroup;
using _01_MROQuery.Contracts.Slides;
using _01_MROQuery.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrganizationManagement.Application;
using OrganizationManagement.Application.Contracts.ApprovalAuthority;
using OrganizationManagement.Application.Contracts.Country;
using OrganizationManagement.Application.Contracts.Organization;
using OrganizationManagement.Application.Contracts.OrganizationAviationCode;
using OrganizationManagement.Application.Contracts.OrganizationDepartment;
using OrganizationManagement.Application.Contracts.OrganizationPicture;
using OrganizationManagement.Application.Contracts.OrganizationPosition;
using OrganizationManagement.Configuration.Permissions;
using OrganizationManagement.Domain.ApprovalAutorityAgg;
using OrganizationManagement.Domain.OrganizationAgg;
using OrganizationManagement.Domain.OrganizationAviationCodeAgg;
using OrganizationManagement.Domain.OrganizationDepartmentAgg;
using OrganizationManagement.Domain.OrganizationGroupAgg;
using OrganizationManagement.Domain.OrganizationPictureAgg;
using OrganizationManagement.Domain.OrganizationPositionAgg;
using OrganizationManagement.Infrastructure.EFCore;
using OrganizationManagement.Infrastructure.EFCore.Repository;

namespace OrganizationManagement.Configuration
{
    public class OrganizationManagementBootstrapper
    {
        public static void Configure(IServiceCollection services, string connectionString)
        {
            services.AddTransient<IOrganizationGroupApplication, OrganizationGroupApplication>();
            services.AddTransient<IOrganizationGroupRepository, OrganizationGroupRepository>();

            services.AddTransient<IOrganizationApplication, OrganizationApplication>();
            services.AddTransient<IOrganizationRepository, OrganizationRepository>();
            services.AddTransient<IOrganizationCapabilityChecker, OrganizationCapabilityChecker>();

            services.AddTransient<IOrganizationPictureApplication, OrganizationPictureApplication>();
            services.AddTransient<IOrganizationPictureRepository, OrganizationPictureRepository>();

            //services.AddTransient<IPersonApplication, CountryApplication>();
            //services.AddTransient<IPersonRepository, CountryRepository>();

            services.AddTransient<IOrganizationAviationCodeApplication, OrganizationAviationCodeApplication>();
            services.AddTransient<IOrganizationAviationCodeRepository, OrganizationAviationCodeRepository>();

            services.AddTransient<IApprovalAuthorityApplication, ApprovalAuthorityApplication>();
            services.AddTransient<IApprovalAuthorityRepository, ApprovalAuthorityRepository>();

            services.AddTransient<IOrganizationDepartmentApplication, OrganizationDepartmentApplication>();
            services.AddTransient<IOrganizationDepartmentRepository, OrganizationDepartmentRepository>();

            services.AddTransient<IOrganizationPositionApplication, OrganizationPositionApplication>();
            services.AddTransient<IOrganizationPositionRepository, OrganizationPositionRepository>();



            services.AddTransient<IPermissionExposer, OrganizationPermissionExposer>();

            services.AddDbContext<OrganizationContext>(x => x.UseSqlServer(connectionString));
        }
    }
}
