using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.IssueRequest;
using PartManagement.Application.Contracts.Inventory.IssueRequest.Commands;
using PartManagement.Application.Contracts.Inventory.IssueRequest.DTOs;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.IssueRequests
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)] public long? StoreId { get; set; }
        [BindProperty(SupportsGet = true)] public IssueRequestStatus? Status { get; set; }

        public List<IssueRequestDto> Items { get; set; } = new();
        public SelectList Stores { get; set; }
        public SelectList StatusOptions { get; set; }

        [BindProperty] public CreateIssueRequestCommand CreateCommand { get; set; } = new();
        [BindProperty] public ApproveIssueRequestCommand ApproveCommand { get; set; } = new();

        private readonly IIssueRequestApplication _requestApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IIssueRequestApplication requestApplication,
            IStoreApplication storeApplication,
            IAuthHelper authHelper)
        {
            _requestApplication = requestApplication;
            _storeApplication = storeApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            LoadLookups();
            Items = _requestApplication.Search(StoreId, Status) ?? new List<IssueRequestDto>();
        }

        public IActionResult OnPostCreate()
        {
            var result = _requestApplication.Create(CreateCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId = CreateCommand.StoreId, message = Message });
        }

        public IActionResult OnPostSubmit(long id)
        {
            var result = _requestApplication.Submit(id);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostApprove()
        {
            var result = _requestApplication.Approve(ApproveCommand);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostReject(long id)
        {
            var result = _requestApplication.Reject(new RejectIssueRequestCommand { IssueRequestId = id });
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, Status, message = Message });
        }

        public IActionResult OnPostCancel(long id)
        {
            var result = _requestApplication.Cancel(id);
            Message = result.IsSucceeded ? result.Message : "خطا: " + result.Message;
            return RedirectToPage(new { StoreId, Status, message = Message });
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
                new { Id = (int)IssueRequestStatus.Draft, Name = "Draft" },
                new { Id = (int)IssueRequestStatus.Submitted, Name = "Submitted" },
                new { Id = (int)IssueRequestStatus.Approved, Name = "Approved" },
                new { Id = (int)IssueRequestStatus.Rejected, Name = "Rejected" },
                new { Id = (int)IssueRequestStatus.Issued, Name = "Issued" },
                new { Id = (int)IssueRequestStatus.Cancelled, Name = "Cancelled" },
            }, "Id", "Name", Status.HasValue ? (int)Status.Value : (int?)null);
        }
    }
}