using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Return;
using PartManagement.Application.Contracts.Inventory.Return.Commands;
using PartManagement.Application.Contracts.Inventory.Return.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Returns
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        public List<ReturnableItemDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList SourceTypeOptions { get; set; }

        [BindProperty]
        public ReturnToStockCommand Command { get; set; } = new();

        private readonly IReturnToStockApplication _returnApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IReturnToStockApplication returnApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _returnApplication = returnApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _returnApplication.GetReturnableItems(StoreId) ?? new();
        }

        public IActionResult OnPostReturn()
        {
            if (Command == null || Command.InventoryItemId <= 0)
            {
                Message = "خطا: قلم نامعتبر است.";
                return RedirectToPage(new { StoreId, message = Message });
            }

            if (Command.Quantity <= 0)
                Command.Quantity = 1;

            if (string.IsNullOrWhiteSpace(Command.SourceType))
                Command.SourceType = "Manual";

            // انبار مقصد: اگر خالی، همان فیلتر صفحه
            if (!Command.StoreId.HasValue)
                Command.StoreId = StoreId;

            var result = _returnApplication.Return(Command);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new();
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            SourceTypeOptions = new SelectList(new[]
            {
                new { Id = "Manual", Name = "Manual / دستی" },
                new { Id = "AircraftReturn", Name = "Aircraft Return / برگشت از هواپیما" },
                new { Id = "ShopReturn", Name = "Shop Return / برگشت از شاپ" },
                new { Id = "Unused", Name = "Unused / مصرف‌نشده" },
            }, "Id", "Name");
        }
    }
}