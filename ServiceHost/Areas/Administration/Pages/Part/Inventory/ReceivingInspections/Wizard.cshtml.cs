using _0_Framework.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection.Commands;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection.DTOs;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg.Enum;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.ReceivingInspections
{
    public class WizardModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public long ResultId { get; set; }

        public ReceivingInspectionWizardDto Wizard { get; set; }
        public string Message { get; set; }
        public bool CanAnswer { get; set; }

        private readonly IReceivingInspectionApplication _inspectionApplication;
        private readonly IAuthHelper _authHelper;

        public WizardModel(
            IReceivingInspectionApplication inspectionApplication,
            IAuthHelper authHelper)
        {
            _inspectionApplication = inspectionApplication;
            _authHelper = authHelper;
        }

        public IActionResult OnGet(long resultId)
        {
            ResultId = resultId;
            Load(resultId);

            if (Wizard == null)
                return NotFound();

            if (Wizard.Status == InspectionStatus.Pending)
            {
                var start = _inspectionApplication.Start(new StartInspectionCommand
                {
                    ResultId = resultId,
                    InspectorUserId = _authHelper.CurrentAccountId()
                });

                if (!start.IsSucceeded)
                    Message = start.Message;

                Load(resultId);
            }

            return Page();
        }

        public IActionResult OnPostAnswer(long resultId, int stepIndex, int outcome, string remark)
        {
            var result = _inspectionApplication.AnswerStep(new AnswerWizardStepCommand
            {
                ResultId = resultId,
                StepIndex = stepIndex,
                Outcome = (CheckOutcome)outcome,
                Remark = remark,
                UserId = _authHelper.CurrentAccountId()
            });

            TempData["Message"] = result.Message;
            return RedirectToPage(new { resultId });
        }

        public IActionResult OnPostComplete(long resultId, int finalStatus, string notes)
        {
            var result = _inspectionApplication.Complete(new CompleteInspectionCommand
            {
                ResultId = resultId,
                FinalStatus = (InspectionStatus)finalStatus,
                InspectorUserId = _authHelper.CurrentAccountId(),
                Notes = notes
            });

            return RedirectToPage(
                "/Part/Inventory/Receipts/Index",
                new { area = "Administration", message = result.Message });
        }

        public IActionResult OnPostOverride(long resultId, string reason)
        {
            if (!_authHelper.CurrentAccountIsAdmin()
                && !_authHelper.CurrentAccountIsOrganizationAdmin())
            {
                Message = "فقط ادمین مجاز به Override است.";
                Load(resultId);
                return Page();
            }

            var result = _inspectionApplication.Override(new OverrideInspectionCommand
            {
                ResultId = resultId,
                AuthorizedUserId = _authHelper.CurrentAccountId(),
                Reason = reason
            });

            if (!result.IsSucceeded)
            {
                Message = result.Message;
                Load(resultId);
                return Page();
            }

            return RedirectToPage(
                "/Part/Inventory/Receipts/Index",
                new { area = "Administration", message = result.Message });
        }

        private void Load(long resultId)
        {
            Wizard = _inspectionApplication.GetWizard(resultId);
            if (Wizard == null)
                return;

            CanAnswer =
                Wizard.Status == InspectionStatus.InProgress
                || Wizard.Status == InspectionStatus.Pending
                || Wizard.Status == InspectionStatus.NeedsMoreInspection;

            if (TempData["Message"] is string msg)
                Message = msg;
        }
    }
}