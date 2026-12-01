namespace PartManagement.Application.Contracts.Inventory.Issue.Commands
{
    public class IssueLineInput
    {
        public long InventoryItemId { get; set; }
        public decimal Quantity { get; set; } = 1;
        public string OverrideReason { get; set; }
    }
}
