using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Queries;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.InventoryItems.OnHands
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public InventoryOnHandQueryModel Query { get; set; } = new InventoryOnHandQueryModel();

        public List<InventoryOnHandDto> Items { get; set; } = new List<InventoryOnHandDto>();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }

        private readonly IInventoryItemQuery _inventoryItemQuery;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IInventoryItemQuery inventoryItemQuery,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _inventoryItemQuery = inventoryItemQuery;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet()
        {
            LoadLookups();
            Items = _inventoryItemQuery.SearchOnHand(Query) ?? new List<InventoryOnHandDto>();
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId);
            Stores = new SelectList(stores, "Id", "Name", Query.StoreId);

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)InventoryStatus.InStock, Name = "InStock" },
                new { Id = (int)InventoryStatus.Allocated, Name = "Allocated" },
                new { Id = (int)InventoryStatus.Installed, Name = "Installed" },
                new { Id = (int)InventoryStatus.OutForRepair, Name = "OutForRepair" },
                new { Id = (int)InventoryStatus.Quarantined, Name = "Quarantined" },
                new { Id = (int)InventoryStatus.Scrapped, Name = "Scrapped" },
                new { Id = (int)InventoryStatus.InTransit, Name = "InTransit" },
                new { Id = (int)InventoryStatus.Issued, Name = "Issued" },
                new { Id = (int)InventoryStatus.Unknown, Name = "Unknown" },
            }, "Id", "Name", Query.Status.HasValue ? (int)Query.Status.Value : (int?)null);
        }
    }
}