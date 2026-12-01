using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Issue.Commands;
using PartManagement.Application.Contracts.Inventory.Issue.DTOs;

namespace PartManagement.Application.Contracts.Inventory.Issue
{
    public interface IIssueApplication
    {
        /// <summary>
        /// خروج تک‌قلم (مسیر ساده فاز ۱)
        /// </summary>
        OperationResult Issue(IssueCommand command);

        /// <summary>
        /// خروج چندخطی — فاز بعد؛ فعلاً می‌توان NotImplemented یا همان حلقه روی Issue باشد
        /// </summary>
        OperationResult IssueBatch(IList<IssueLineInput> lines, string note);

        /// <summary>
        /// موجودی‌های قابل خروج برای یک Store (اختیاری برای UI)
        /// </summary>
        List<IssueCandidateDto> GetIssuableItems(long? storeId);

        /// <summary>
        /// آیا این قلم با توجه به Putaway/Override قابل خروج است؟
        /// </summary>
        bool CanIssueItem(long inventoryItemId, out string reason, out bool requiresOverride);
    }
}