using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.StockLevel;
using PartManagement.Application.Contracts.Inventory.StockLevel.Commands;
using PartManagement.Application.Contracts.Inventory.StockLevel.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.StockLevels
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)] public long? StoreId { get; set; }
        [BindProperty(SupportsGet = true)] public long? PartId { get; set; }
        [BindProperty(SupportsGet = true)] public bool? IsActive { get; set; } = true;

        public List<PartStoreStockLevelDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }

        [BindProperty] public CreatePartStoreStockLevelCommand CreateCommand { get; set; } = new();
        [BindProperty] public EditPartStoreStockLevelCommand EditCommand { get; set; } = new();

        private readonly IPartStoreStockLevelApplication _levelApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IPartStoreStockLevelApplication levelApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _levelApplication = levelApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _levelApplication.Search(StoreId, PartId, IsActive) ?? new List<PartStoreStockLevelDto>();
        }

        public IActionResult OnPostCreate()
        {
            var result = _levelApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, PartId, IsActive, message = Message });
        }

        public IActionResult OnPostEdit()
        {
            var result = _levelApplication.Edit(EditCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, PartId, IsActive, message = Message });
        }

        public IActionResult OnPostRemove(long id)
        {
            var result = _levelApplication.Remove(new RemovePartStoreStockLevelCommand { Id = id });
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, PartId, IsActive, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();
            var stores = _storeApplication.GetStoresBy(orgId);
            Stores = new SelectList(stores, "Id", "Name", StoreId);
        }
    }
}
