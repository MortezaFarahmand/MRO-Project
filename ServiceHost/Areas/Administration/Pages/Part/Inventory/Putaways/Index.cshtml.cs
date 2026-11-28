using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Putaway;
using PartManagement.Application.Contracts.Inventory.Putaway.Commands;
using PartManagement.Application.Contracts.Inventory.Putaway.DTOs;
using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Application.Contracts.Stock.StoreZone;
using PartManagement.Domain.StockAgg.StoreAgg;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Putaways
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }
        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }
        public List<PutAwayCandidateDto> Candidates { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList Zones { get; set; }

        private readonly IPutawayApplication _putawayApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IStoreZoneApplication _storeZoneApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IPutawayApplication putawayApplication,
            IStoreApplication storeApplication,
            IStoreZoneApplication storeZoneApplication,
            IAuthHelper authHelper)
        {
            _putawayApplication = putawayApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
            _storeZoneApplication = storeZoneApplication;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new();
            // اگر متد فرق دارد: Search(new StoreSearchModel { OrganizationId = orgId })
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            Candidates = _putawayApplication.GetCandidates(StoreId) ?? new();

            // نمونه ساده اگر همه Candidates یک Store دارند:
            long? storeId = StoreId;
            if (!storeId.HasValue && Candidates.Any())
                storeId = Candidates.First().StoreId;

            if (storeId.HasValue && storeId > 0)
            {
                var zones = _storeZoneApplication.GetByStore(storeId.Value) // نام متد خودت
                             ?? new List<StoreZoneDto>();
                Zones = new SelectList(
                    zones.Select(z => new { z.Id, Text = $"{z.Code} - {z.Name}" }),
                    "Id", "Text");
            }
            else
            {
                Zones = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }

        public IActionResult OnGetZones(long storeId)
        {
            var zones = _storeZoneApplication.GetByStore(storeId) ?? new List<StoreZoneDto>();
            return new JsonResult(zones.Select(z => new { id = z.Id, text = $"{z.Code} - {z.Name}" }));
        }

        /// <summary>
        /// یک‌قلم: ساخت Draft تک‌خطی + Confirm فوری (مسیر سریع)
        /// </summary>
        public IActionResult OnPostQuickPutAway(
            long inventoryItemId,
            long storeId,
            long toZoneId,
            long? suggestedZoneId,
            string note)
        {
            var result = _putawayApplication.CreateAndConfirm(new CreatePutawayCommand
            {
                StoreId = storeId,
                SourceType = "Manual",
                Note = note,
                Lines = new List<PutAwayLineInput>
                {
                    new PutAwayLineInput
                    {
                        InventoryItemId = inventoryItemId,
                        ToZoneId = toZoneId,
                        UsedSystemSuggestion = suggestedZoneId.HasValue && suggestedZoneId == toZoneId,
                        SuggestedZoneId = suggestedZoneId
                    }
                }
            });

            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId = StoreId, message = Message });
        }

        public IActionResult OnPostConfirm(long putawayId)
        {
            var result = _putawayApplication.Confirm(
                new ConfirmPutawayCommand { PutawayId = putawayId });

            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnPostCancel(long putawayId)
        {
            var result = _putawayApplication.Cancel(
                new CancelPutawayCommand { PutawayId = putawayId });

            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, message = Message });
        }

        public IActionResult OnGetSuggest(long inventoryItemId)
        {
            var suggestion = _putawayApplication.Suggest(inventoryItemId);
            return new JsonResult(suggestion);
        }
    }
}