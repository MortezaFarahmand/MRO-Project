using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Scrap;
using PartManagement.Application.Contracts.Inventory.Scrap.Commands;
using PartManagement.Application.Contracts.Inventory.Scrap.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;
using System.Collections.Generic;
using System.Globalization;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Scraps
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        [BindProperty(SupportsGet = true)]
        public StockScrapStatus? Status { get; set; }

        public List<ScrapDto> Items { get; set; } = new List<ScrapDto>();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }
        public SelectList ReasonOptions { get; set; }

        [BindProperty]
        public CreateScrapCommand CreateCommand { get; set; } = new CreateScrapCommand();

        private readonly IStockScrapApplication _scrapApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockScrapApplication scrapApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _scrapApplication = scrapApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _scrapApplication.Search(StoreId, Status) ?? new List<ScrapDto>();
        }

        public IActionResult OnPostCreate()
        {
            CreateCommand.Lines = new List<ScrapLineInput>();

            var raw = Request.Form["LineEntries"].ToString();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                var segments = raw.Split(new[] { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (var segment in segments)
                {
                    var pair = segment.Split(':');
                    if (pair.Length >= 1 && long.TryParse(pair[0].Trim(), out var itemId))
                    {
                        decimal qty = 1;
                        if (pair.Length >= 2)
                        {
                            decimal.TryParse(
                                pair[1].Trim(),
                                NumberStyles.Any,
                                CultureInfo.InvariantCulture,
                                out qty);
                            if (qty <= 0)
                                qty = 1;
                        }

                        CreateCommand.Lines.Add(new ScrapLineInput
                        {
                            InventoryItemId = itemId,
                            Quantity = qty
                        });
                    }
                }
            }

            var result = _scrapApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostConfirm(long id)
        {
            var result = _scrapApplication.Confirm(new ConfirmScrapCommand { ScrapId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _scrapApplication.Cancel(new CancelScrapCommand { ScrapId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new ();
            // اگر GetStoresBy لیست DTO با Id/Name برمی‌گرداند:
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)StockScrapStatus.Draft, Name = "Draft" },
                new { Id = (int)StockScrapStatus.Confirmed, Name = "Confirmed" },
                new { Id = (int)StockScrapStatus.Cancelled, Name = "Cancelled" },
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);

            ReasonOptions = new SelectList(new[]
            {
                new { Id = (int)StockScrapReason.BeyondRepair, Name = "Beyond Repair / غیرقابل تعمیر" },
                new { Id = (int)StockScrapReason.Damaged, Name = "Damaged / آسیب‌دیده" },
                new { Id = (int)StockScrapReason.Expired, Name = "Expired / منقضی" },
                new { Id = (int)StockScrapReason.Obsolete, Name = "Obsolete / منسوخ" },
                new { Id = (int)StockScrapReason.LostInProcess, Name = "Lost in Process" },
                new { Id = (int)StockScrapReason.QualityReject, Name = "Quality Reject" },
                new { Id = (int)StockScrapReason.Other, Name = "Other" },
            }, "Id", "Name");
        }
    }
}