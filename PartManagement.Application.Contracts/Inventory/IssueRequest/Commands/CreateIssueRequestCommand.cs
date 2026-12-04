
namespace PartManagement.Application.Contracts.Inventory.IssueRequest.Commands
{
    public class CreateIssueRequestCommand
    {
        public long StoreId { get; set; }
        public long? WorkOrderId { get; set; }
        public long? AircraftId { get; set; }
        public string Note { get; set; }
        public List<IssueRequestLineInput> Lines { get; set; } = new();
    }
}