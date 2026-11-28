
namespace PartManagement.Application.Contracts.Inventory.Receipt.Commands
{
    public class AcceptReceiptLineCommand
    {
        public long ReceiptId { get; set; }
        public long LineId { get; set; }
        public decimal QtyAccepted { get; set; }
        public long? ZoneId { get; set; }
        public long? InventoryItemId { get; set; }
    }
}
