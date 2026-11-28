
namespace PartManagement.Application.Contracts.Inventory.Receipt.Commands
{
    public class AddReceiptLineCommand
    {
        public long ReceiptId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public decimal QtyExpected { get; set; }
        public string Unit { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
    }
}
