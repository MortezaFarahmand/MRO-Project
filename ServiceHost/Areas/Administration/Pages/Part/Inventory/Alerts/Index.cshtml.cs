using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.StockLevel.Queries;
using PartManagement.Application.Contracts.Stock.Store;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Alerts
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public StockAlertQueryModel Query { get; set; } = new StockAlertQueryModel();

        public List<StockAlertDto> Alerts { get; set; } = new();
        public SelectList Stores { get; set; }

        private readonly IStockLevelQuery _stockLevelQuery;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockLevelQuery stockLevelQuery,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _stockLevelQuery = stockLevelQuery;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId);
            Stores = new SelectList(stores, "Id", "Name", Query.StoreId);
            Alerts = _stockLevelQuery.GetAlerts(Query) ?? new List<StockAlertDto>();
        }
    }
}
