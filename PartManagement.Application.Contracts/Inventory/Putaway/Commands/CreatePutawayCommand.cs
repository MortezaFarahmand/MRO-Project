
namespace PartManagement.Application.Contracts.Inventory.Putaway.Commands
{
    public class CreatePutawayCommand
    {
        public long StoreId { get; set; }
        public long? ReceiptId { get; set; }
        public string SourceType { get; set; } = "Receipt";
        public long? SourceDocumentId { get; set; }
        public string Note { get; set; }
        public List<PutAwayLineInput> Lines { get; set; } = new();
    }
}
