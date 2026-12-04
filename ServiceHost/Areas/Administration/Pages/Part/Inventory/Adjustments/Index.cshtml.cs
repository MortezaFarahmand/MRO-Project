using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Adjustment;
using PartManagement.Application.Contracts.Inventory.Adjustment.Commands;
using PartManagement.Application.Contracts.Inventory.Adjustment.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;
using System.Collections.Generic;
using System.Globalization;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Adjustments
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        [BindProperty(SupportsGet = true)]
        public StockAdjustmentStatus? Status { get; set; }

        public List<AdjustmentDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }
        public SelectList ReasonOptions { get; set; }

        [BindProperty]
        public CreateAdjustmentCommand CreateCommand { get; set; } = new();

        private readonly IStockAdjustmentApplication _adjustmentApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockAdjustmentApplication adjustmentApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _adjustmentApplication = adjustmentApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _adjustmentApplication.Search(StoreId, Status) ?? new();
        }

        public IActionResult OnPostCreate()
        {
            CreateCommand.Lines ??= new List<AdjustmentLineInput>();

            // فرمت: itemId:qtyAfter  مثلاً  10:5,12:0,15:3
            var raw = Request.Form["LineEntries"].ToString();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                var parts = raw.Split(new[] { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var pair = part.Split(':');
                    if (pair.Length >= 1
                        && long.TryParse(pair[0].Trim(), out var itemId))
                    {
                        decimal qtyAfter = 0;
                        if (pair.Length >= 2)
                            decimal.TryParse(pair[1].Trim(), NumberStyles.Any,
                                CultureInfo.InvariantCulture, out qtyAfter);

                        CreateCommand.Lines.Add(new AdjustmentLineInput
                        {
                            InventoryItemId = itemId,
                            QuantityAfter = qtyAfter
                        });
                    }
                }
            }

            var result = _adjustmentApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostConfirm(long id)
        {
            var result = _adjustmentApplication.Confirm(
                new ConfirmAdjustmentCommand { AdjustmentId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _adjustmentApplication.Cancel(
                new CancelAdjustmentCommand { AdjustmentId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new();
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)StockAdjustmentStatus.Draft, Name = "Draft" },
                new { Id = (int)StockAdjustmentStatus.Confirmed, Name = "Confirmed" },
                new { Id = (int)StockAdjustmentStatus.Cancelled, Name = "Cancelled" },
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);

            ReasonOptions = new SelectList(new[]
            {
                new { Id = (int)StockAdjustmentReason.CycleCount, Name = "Cycle Count / انبارگردانی" },
                new { Id = (int)StockAdjustmentReason.Found, Name = "Found / پیدا شدن" },
                new { Id = (int)StockAdjustmentReason.Loss, Name = "Loss / کسری" },
                new { Id = (int)StockAdjustmentReason.Damage, Name = "Damage / آسیب" },
                new { Id = (int)StockAdjustmentReason.DataCorrection, Name = "Data Correction / اصلاح داده" },
                new { Id = (int)StockAdjustmentReason.Other, Name = "Other" },
            }, "Id", "Name");
        }
    }
}