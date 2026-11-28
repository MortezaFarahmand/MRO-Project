using _0_Framework.Application;
using _01_MROQuery.Contracts.Organization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Receipt;
using PartManagement.Application.Contracts.Inventory.Receipt.Commands;
using PartManagement.Application.Contracts.Inventory.Receipt.DTOs;
using PartManagement.Application.Contracts.Inventory.Receipt.Queries;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg.Enum;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.Receipts
{
    public class IndexModel : PageModel
    {
        

        [BindProperty(SupportsGet = true)]
        public SearchReceiptQuery SearchModel { get; set; } = new();
        [TempData] public string Message { get; set; }
        public List<ReceiptDto> Receipts { get; set; } = new();
        public SelectList Organizations { get; set; }
        public SelectList Stores { get; set; }
        public bool IsSystemAdmin { get; set; }
        public bool IsOrganizationAdmin { get; set; }

        private readonly IReceiptApplication _receiptApplication;
        private readonly IStoreApplication _storeApplication;
        private readonly IOrganizationQuery _organizationQuery;
        private readonly IReceivingInspectionApplication _inspectionApplication;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IReceiptApplication receiptApplication,
            IStoreApplication storeApplication,
            IOrganizationQuery organizationQuery,
            IReceivingInspectionApplication inspectionApplication,
            IAuthHelper authHelper)
        {
            _receiptApplication = receiptApplication;
            _storeApplication = storeApplication;
            _organizationQuery = organizationQuery;
            _inspectionApplication = inspectionApplication;
            _authHelper = authHelper;
        }

        public void OnGet(string message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            IsSystemAdmin = _authHelper.CurrentAccountIsAdmin();
            IsOrganizationAdmin = _authHelper.CurrentAccountIsOrganizationAdmin();
            var orgId = _authHelper.CurrentAccountOrganizationId();

            if (!IsSystemAdmin)
                SearchModel.OrganizationId = orgId;

            var orgs = _organizationQuery.GetAllowedOrganizations(orgId ?? 0);
            Organizations = new SelectList(orgs, "Id", "NameEn", SearchModel.OrganizationId);

            // لیست انبارهای مجاز – متد واقعی خودت
            var storeOrg = SearchModel.OrganizationId ?? orgId;
            Stores = new SelectList(
                _storeApplication.GetStoresBy(storeOrg) ?? new(),
                "Id", "Name", SearchModel.StoreId);

            Receipts = _receiptApplication.Search(SearchModel) ?? new();
        }

        public IActionResult OnGetCreate()
        {
            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var orgId = _authHelper.CurrentAccountOrganizationId();

            var command = new CreateReceiptCommand();

            if (!isAdmin)
                command.OrganizationId = orgId;

            var orgs = _organizationQuery.GetAllowedOrganizations(orgId ?? 0) ?? new();
            command.Organizations = orgs
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(x.NameFa) ? x.NameEn : x.NameFa,
                    Selected = command.OrganizationId == x.Id
                }).ToList();

            // Store — همان الگوی InventoryItems
            var storeOrgId = command.OrganizationId ?? orgId;
            var stores = _storeApplication.Search(new StoreSearchModel
            {
                // اگر فیلتر سازمان دارد:
                OrganizationId = storeOrgId
            }) ?? new();

            command.Stores = stores
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Code} - {x.Name}"
                }).ToList();

            command.IsOrganizationLocked = !isAdmin;

            return Partial("./Create", command);
        }

        public JsonResult OnPostCreate(CreateReceiptCommand command)
        {
            var result = _receiptApplication.Create(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetEdit(long id)
        {
            var details = _receiptApplication.GetDetails(id);
            if (details == null) return NotFound();

            var cmd = new EditReceiptCommand
            {
                Id = details.Id,
                Number = details.Number,
                StoreId = details.StoreId,
                SupplierName = details.SupplierName,
                ReferenceDoc = details.ReferenceDoc,
                Note = details.Note
            };

            // پر کردن Stores مثل Create
            var orgId = details.OrganizationId;
            var stores = _storeApplication.Search(new StoreSearchModel { OrganizationId = orgId }) ?? new();
            cmd.Stores = stores.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Code} - {x.Name}"
            }).ToList();

            return Partial("./Edit", cmd);
        }

        public JsonResult OnPostEdit(EditReceiptCommand command)
        {
            return new JsonResult(_receiptApplication.Edit(command));
        }

        public IActionResult OnGetStartInspection(long id)
        {
            var result = _receiptApplication.StartInspection(
                new StartReceiptInspectionCommand { ReceiptId = id });

            var text = result.IsSucceeded
                ? (result.Message ?? "انجام شد.")
                : ("خطا: " + (result.Message ?? "نامشخص"));

            return RedirectToPage("./Index", new { message = text });
        }

        public IActionResult OnGetCancel(long id)
        {
            var result = _receiptApplication.Cancel(
                new CancelReceiptCommand { ReceiptId = id });
            return RedirectToPage("./Index", new { message = result.Message });
        }

        /// <summary>لیست بازرسی‌های یک سند – لینک به Wizard</summary>
        public IActionResult OnGetInspections(long id)
        {
            var list = _inspectionApplication.GetByReceipt(id) ?? new();
            var pending = list.FirstOrDefault(x =>
                x.Status == InspectionStatus.Pending
                || x.Status == InspectionStatus.InProgress
                || x.Status == InspectionStatus.NeedsMoreInspection);

            if (pending == null)
            {
                var msg = list.Count == 0
                    ? "بازرسی‌ای نیست. ابتدا Start Inspection بزنید."
                    : "بازرسی باز باقی نمانده است.";
                return RedirectToPage("./Index", new { message = msg });
            }

            return RedirectToPage(
                "/Part/Inventory/ReceivingInspections/Wizard",
                new { area = "Administration", resultId = pending.Id });
        }

        private void FillCreateLookups(CreateReceiptCommand command)
        {
            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var orgId = _authHelper.CurrentAccountOrganizationId();

            if (!isAdmin)
                command.OrganizationId = orgId;

            var orgs = _organizationQuery.GetAllowedOrganizations(orgId ?? 0);
            // برای SelectList روی Partial، پراپرتی‌های کمکی روی Command یا ViewModel بگذار
            // اگر CreateReceiptCommand فیلد SelectList ندارد، از ViewData استفاده کن:
            ViewData["Organizations"] = new SelectList(orgs, "Id", "NameEn", command.OrganizationId);
            ViewData["Stores"] = new SelectList(
                _storeApplication.GetStoresBy(command.OrganizationId ?? orgId) ?? new(),
                "Id", "Name");
            ViewData["IsOrganizationLocked"] = !isAdmin;
        }
    }
}
