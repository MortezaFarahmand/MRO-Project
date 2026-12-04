using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.StockCount;
using PartManagement.Application.Contracts.Inventory.StockCount.Commands;
using PartManagement.Application.Contracts.Inventory.StockCount.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.StockCountAgg;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.StockCounts
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)] public long? StoreId { get; set; }
        [BindProperty(SupportsGet = true)] public StockCountStatus? Status { get; set; }

        public List<StockCountDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }

        [BindProperty] public CreateStockCountCommand StartCommand { get; set; } = new();
        [BindProperty] public SaveStockCountCommand SaveCommand { get; set; } = new();
        [BindProperty] public long OverrideCountId { get; set; }
        [BindProperty] public string OverrideNote { get; set; }

        public StockCountDto OpenCount { get; set; }

        private readonly IStockCountApplication _countApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockCountApplication countApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _countApplication = countApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _countApplication.Search(StoreId, Status) ?? new List<StockCountDto>();

            if (StoreId.HasValue)
                OpenCount = _countApplication.GetOpen(StoreId.Value);
        }

        public IActionResult OnPostStart()
        {
            var result = _countApplication.Create(StartCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId = StartCommand.StoreId, message = Message });
        }

        public IActionResult OnPostSave()
        {
            var result = _countApplication.Save(SaveCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnPostConfirm(long id)
        {
            var result = _countApplication.Confirm(new ConfirmStockCountCommand { StockCountId = id });
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnPostAdvanceStage(long id)
        {
            var result = _countApplication.AdvanceStage(id);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnPostOverride(long id, string note)
        {
            var result = _countApplication.SetOverride(id, note);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _countApplication.Cancel(id);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin() ? (long?)null : _authHelper.CurrentAccountOrganizationId();
            var stores = _storeApplication.GetStoresBy(orgId);
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)StockCountStatus.Draft, Name = "Draft" },
                new { Id = (int)StockCountStatus.Confirmed, Name = "Confirmed" },
                new { Id = (int)StockCountStatus.Cancelled, Name = "Cancelled" }
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);
        }
    }
}