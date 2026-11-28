
namespace PartManagement.Application.Contracts.Inventory.Receipt.Commands
{
    public class RejectReceiptLineCommand
    {
        public long ReceiptId { get; set; }
        public long LineId { get; set; }
        public string Reason { get; set; }
    }
}
