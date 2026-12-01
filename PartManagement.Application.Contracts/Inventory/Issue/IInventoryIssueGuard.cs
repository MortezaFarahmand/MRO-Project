using PartManagement.Application.Contracts.Inventory.InventoryItem.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;

namespace PartManagement.Application.Contracts.Inventory.Issue
{
    public interface IInventoryIssueGuard
    {
        /// <summary>
        /// آیا خروج از نظر Putaway اجباری مجاز است؟
        /// </summary>
        bool CanIssue(Domain.InventoryAgg.InventoryItemAgg.InventoryItem item, out string reason, out bool usedOverride);
    }
}
