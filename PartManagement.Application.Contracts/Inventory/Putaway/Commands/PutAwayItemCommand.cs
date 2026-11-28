
namespace PartManagement.Application.Contracts.Inventory.Putaway.Commands
{
    public class PutAwayItemCommand
    {
        public long InventoryItemId { get; set; }
        public long ToZoneId { get; set; }
        public long? ReceiptId { get; set; } // برای RelatedDocument
        public string Note { get; set; }
    }
}
