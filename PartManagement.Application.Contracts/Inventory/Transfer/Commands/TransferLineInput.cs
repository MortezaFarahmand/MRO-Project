namespace PartManagement.Application.Contracts.Inventory.Transfer.Commands
{
    public class TransferLineInput
    {
        public long InventoryItemId { get; set; }
        public decimal Quantity { get; set; } = 1;
    }

    
}
