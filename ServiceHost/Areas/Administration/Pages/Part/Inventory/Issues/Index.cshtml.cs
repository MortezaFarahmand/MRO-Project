using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Issue;
using PartManagement.Application.Contracts.Inventory.Issue.Commands;
using PartManagement.Application.Contracts.Inventory.Issue.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Issues
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        public List<IssueCandidateDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList PurposeOptions { get; set; }

        public bool CanOverridePendingPutaway { get; private set; }

        [BindProperty]
        public IssueCommand Command { get; set; } = new();

        private readonly IIssueApplication _issueApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IIssueApplication issueApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _issueApplication = issueApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            CanOverridePendingPutaway =
                _authHelper.CurrentAccountIsAdmin()
                || _authHelper.CurrentAccountIsOrganizationAdmin();
                ////|| _authHelper.HasPermission("Inventory_IssueOverridePendingPutaway");

            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var stores = _storeApplication.GetStoresBy(orgId) ?? new();
            Stores = new SelectList(stores, "Id", "Name", StoreId);

            PurposeOptions = new SelectList(
                new[]
                {
                    new { Id = (int)IssuePurpose.General, Name = "General / عمومی" },
                    new { Id = (int)IssuePurpose.InstallOnAircraft, Name = "Install on Aircraft / نصب" },
                    new { Id = (int)IssuePurpose.SendToShop, Name = "Send to Shop / شاپ" },
                    new { Id = (int)IssuePurpose.WorkOrder, Name = "Work Order" },
                    new { Id = (int)IssuePurpose.LeaseLoan, Name = "Lease / Loan" },
                    new { Id = (int)IssuePurpose.Sale, Name = "Sale / فروش" },
                    new { Id = (int)IssuePurpose.Consume, Name = "Consume / مصرف" },
                    new { Id = (int)IssuePurpose.Other, Name = "Other" },
                }, "Id", "Name");

            Items = _issueApplication.GetIssuableItems(StoreId) ?? new();
        }

        public IActionResult OnPostIssue()
        {
            CanOverridePendingPutaway =
                _authHelper.CurrentAccountIsAdmin()
                || _authHelper.CurrentAccountIsOrganizationAdmin();
                //|| _authHelper.HasPermission("Inventory_IssueOverridePendingPutaway");

            if (Command == null || Command.InventoryItemId <= 0)
            {
                Message = "خطا: قلم نامعتبر است.";
                return RedirectToPage(new { StoreId, message = Message });
            }

            if (Command.Quantity <= 0)
                Command.Quantity = 1;

            var result = _issueApplication.Issue(Command);
            Message = result.IsSucceeded ? result.Message : ("خطا: " + result.Message);
            return RedirectToPage(new { StoreId, message = Message });
        }
    }
}