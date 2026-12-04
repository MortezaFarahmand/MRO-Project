
namespace PartManagement.Application.Contracts.Inventory.IssueRequest.Commands
{
    public class ApproveIssueRequestCommand
    {
        public long IssueRequestId { get; set; }
        public List<IssueRequestApproveLineInput> Lines { get; set; } = new();
    }
}