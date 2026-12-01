using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Transfer;
using PartManagement.Application.Contracts.Inventory.Transfer.Commands;
using PartManagement.Application.Contracts.Inventory.Transfer.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Transfers
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)] public long? FromStoreId { get; set; }
        [BindProperty(SupportsGet = true)] public long? ToStoreId { get; set; }
        [BindProperty(SupportsGet = true)] public StockTransferStatus? Status { get; set; }

        public List<TransferDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }

        [BindProperty] public CreateTransferCommand CreateCommand { get; set; } = new();

        private readonly IStockTransferApplication _transferApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IStockTransferApplication transferApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _transferApplication = transferApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _transferApplication.Search(FromStoreId, ToStoreId, Status) ?? new();
        }

        public IActionResult OnPostCreate()
        {
            if (CreateCommand.Lines == null)
                CreateCommand.Lines = new List<TransferLineInput>();

            // از فیلد متنی: "12,15,18"
            if (!string.IsNullOrWhiteSpace(Request.Form["ItemIds"]))
            {
                var ids = Request.Form["ItemIds"].ToString()
                    .Split(new[] { ',', ' ', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (var s in ids)
                {
                    if (long.TryParse(s.Trim(), out var id))
                        CreateCommand.Lines.Add(new TransferLineInput { InventoryItemId = id, Quantity = 1 });
                }
            }

            var result = _transferApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { FromStoreId, ToStoreId, Status, message = Message });
        }

        public IActionResult OnPostShip(long id)
        {
            var result = _transferApplication.Ship(new ShipTransferCommand { TransferId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { FromStoreId, ToStoreId, Status, message = Message });
        }

        public IActionResult OnPostReceive(long id)
        {
            var result = _transferApplication.Receive(new ReceiveTransferCommand { TransferId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { FromStoreId, ToStoreId, Status, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _transferApplication.Cancel(new CancelTransferCommand { TransferId = id });
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { FromStoreId, ToStoreId, Status, message = Message });
        }

        private void LoadLookups()
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new();
            Stores = new SelectList(stores, "Id", "Name");

            StatusOptions = new SelectList(new[]
            {
                new { Id = (int)StockTransferStatus.Draft, Name = "Draft" },
                new { Id = (int)StockTransferStatus.InTransit, Name = "InTransit" },
                new { Id = (int)StockTransferStatus.Received, Name = "Received" },
                new { Id = (int)StockTransferStatus.Cancelled, Name = "Cancelled" },
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);
        }
    }
}