namespace PartManagement.Application.Contracts.Inventory.Adjustment.Commands
{
    public class AdjustmentLineInput
    {
        public long InventoryItemId { get; set; }
        public decimal QuantityAfter { get; set; }
    }
}
