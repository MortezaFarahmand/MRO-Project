
namespace PartManagement.Application.Contracts.Inventory.IssueRequest.Commands
{
    public class IssueRequestLineInput
    {
        public long PartId { get; set; }
        public decimal QuantityRequested { get; set; }
        public string Note { get; set; }
    }
}