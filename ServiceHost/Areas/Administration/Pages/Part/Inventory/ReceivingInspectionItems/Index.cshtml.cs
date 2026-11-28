using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection.Commands;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection.DTOs;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.ReceivingInspectionItems
{
    public class IndexModel : PageModel
    {
        [TempData] public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Code { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool? IsActive { get; set; }

        public List<InspectionItemDto> Items { get; set; } = new();
        public bool CanManage { get; set; }

        private readonly IReceivingInspectionApplication _application;
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IReceivingInspectionApplication application,
            IAuthHelper authHelper)
        {
            _application = application;
            _authHelper = authHelper;
        }

        public IActionResult OnGet()
        {
            CanManage = _authHelper.CurrentAccountIsAdmin()
                        || _authHelper.CurrentAccountIsOrganizationAdmin();

            if (!CanManage)
            {
                Message = "دسترسی فقط برای ادمین کل / ادمین سازمان است.";
                Items = new();
                return Page();
            }

            Items = _application.SearchItems(Code, IsActive) ?? new();
            return Page();
        }

        public IActionResult OnGetCreate()
        {
            if (!IsManager()) return Forbid();
            return Partial("./Create", new CreateInspectionItemCommand());
        }

        public JsonResult OnPostCreate(CreateInspectionItemCommand command)
        {
            if (!IsManager())
                return new JsonResult(new OperationResult().Failed("دسترسی غیرمجاز."));
            return new JsonResult(_application.CreateItem(command));
        }

        public IActionResult OnGetEdit(long id)
        {
            if (!IsManager()) return Forbid();
            var item = _application.GetItemDetails(id);
            if (item == null) return NotFound();

            var cmd = new EditInspectionItemCommand
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                HelpText = item.HelpText,
                DisplayOrder = item.DisplayOrder,
                IsMandatory = item.IsMandatory,
                AllowNotApplicable = item.AllowNotApplicable,
                ApplicableKeyword = item.ApplicableKeyword,
                StockTypeId = item.StockTypeId
            };
            return Partial("./Edit", cmd);
        }

        public JsonResult OnPostEdit(EditInspectionItemCommand command)
        {
            if (!IsManager())
                return new JsonResult(new OperationResult().Failed("دسترسی غیرمجاز."));
            return new JsonResult(_application.EditItem(command));
        }

        public IActionResult OnGetActivate(long id)
        {
            if (!IsManager()) return Forbid();
            var r = _application.ActivateItem(id);
            Message = r.Message;
            return RedirectToPage("./Index");
        }

        public IActionResult OnGetDeactivate(long id)
        {
            if (!IsManager()) return Forbid();
            var r = _application.DeactivateItem(id);
            Message = r.Message;
            return RedirectToPage("./Index");
        }

        private bool IsManager() =>
            _authHelper.CurrentAccountIsAdmin()
            || _authHelper.CurrentAccountIsOrganizationAdmin();
    }
}
