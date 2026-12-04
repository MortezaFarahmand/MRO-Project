using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Allocation;
using PartManagement.Application.Contracts.Inventory.Allocation.Commands;
using PartManagement.Application.Contracts.Inventory.Allocation.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;
using System.Collections.Generic;
using System.Globalization;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Allocations
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? WorkOrderId { get; set; }

        [BindProperty(SupportsGet = true)]
        public StockAllocationStatus? Status { get; set; }

        public List<AllocationDto> Items { get; set; } = new List<AllocationDto>();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }

        [BindProperty]
        public CreateAllocationCommand CreateCommand { get; set; } = new CreateAllocationCommand();

        private readonly IStockAllocationApplication _allocationApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockAllocationApplication allocationApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _allocationApplication = allocationApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _allocationApplication.Search(StoreId, WorkOrderId, Status)
                    ?? new List<AllocationDto>();
        }

        public IActionResult OnPostCreate()
        {
            CreateCommand.Lines = new List<AllocationLineInput>();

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

                        CreateCommand.Lines.Add(new AllocationLineInput
                        {
                            InventoryItemId = itemId,
                            Quantity = qty
                        });
                    }
                }
            }

            var result = _allocationApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, WorkOrderId, Status, message = Message });
        }

        public IActionResult OnPostConfirm(long id)
        {
            var result = _allocationApplication.Confirm(new ConfirmAllocationCommand { AllocationId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, WorkOrderId, Status, message = Message });
        }

        public IActionResult OnPostRelease(long id)
        {
            var result = _allocationApplication.Release(new ReleaseAllocationCommand { AllocationId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, WorkOrderId, Status, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _allocationApplication.Cancel(new CancelAllocationCommand { AllocationId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, WorkOrderId, Status, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId);
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)StockAllocationStatus.Draft, Name = "Draft" },
                new { Id = (int)StockAllocationStatus.Active, Name = "Active" },
                new { Id = (int)StockAllocationStatus.Released, Name = "Released" },
                new { Id = (int)StockAllocationStatus.Cancelled, Name = "Cancelled" },
                new { Id = (int)StockAllocationStatus.Consumed, Name = "Consumed" },
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);
        }
    }
}