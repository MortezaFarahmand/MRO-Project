namespace PartManagement.Application.Contracts.Inventory.Transfer.Commands
{
    public class CreateTransferCommand
    {
        public long FromStoreId { get; set; }
        public long ToStoreId { get; set; }
        public string Note { get; set; }
        public List<TransferLineInput> Lines { get; set; } = new();
    }

    
}
