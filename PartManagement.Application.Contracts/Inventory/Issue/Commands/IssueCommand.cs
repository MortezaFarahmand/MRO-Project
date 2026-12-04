using PartManagement.Domain.InventoryAgg.StockMovementAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Issue.Commands
{
    public class IssueCommand
    {
        public long InventoryItemId { get; set; }

        /// <summary>برای سریال معمولاً 1؛ برای Batch/مصرفی مقدار خروج</summary>
        public decimal Quantity { get; set; } = 1;

        public long? StoreId { get; set; }
        public long? ToWorkOrderId { get; set; }
        public long? ToAircraftId { get; set; }

        public string Note { get; set; }

        /// <summary>
        /// دلیل خروج وقتی Putaway هنوز Pending و Policy=Mandatory است (Override)
        /// </summary>
        public string OverrideReason { get; set; }
        public IssuePurpose Purpose { get; set; } = IssuePurpose.General;
        public long? IssueRequestId { get; set; }
    }
}
