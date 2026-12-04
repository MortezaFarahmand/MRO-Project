
namespace PartManagement.Application.Contracts.Inventory.IssueRequest.Commands
{
    public class IssueRequestApproveLineInput
    {
        public long LineId { get; set; }
        public decimal QuantityApproved { get; set; }
    }
}