using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServiceHost
{
    public class OrganizationCapabilityPageFilter : IPageFilter
    {
        private readonly IOrganizationCapabilityChecker _capabilityChecker;

        public OrganizationCapabilityPageFilter(IOrganizationCapabilityChecker capabilityChecker)
        {
            _capabilityChecker = capabilityChecker;
        }

        public void OnPageHandlerSelected(PageHandlerSelectedContext context)
        {
        }

        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            if (context.ActionDescriptor is not PageActionDescriptor page)
                return;

            var path = page.ViewEnginePath ?? string.Empty;
            var needsStores = path.StartsWith("/Part/Inventory") || path.StartsWith("/Part/Stock");
            if (!needsStores)
                return;

            if (_capabilityChecker.CurrentHas(OrganizationCapability.Stores))
                return;

            context.Result = new RedirectResult("/Administration");
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
        {
        }
    }
}
