using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.IssueRequest.Commands;
using PartManagement.Application.Contracts.Inventory.IssueRequest.DTOs;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.IssueRequest
{
    public interface IIssueRequestApplication
    {
        OperationResult Create(CreateIssueRequestCommand command);
        OperationResult Submit(long id);
        OperationResult Approve(ApproveIssueRequestCommand command);
        OperationResult Reject(RejectIssueRequestCommand command);
        OperationResult Cancel(long id);
        IssueRequestDto GetDetails(long id);
        List<IssueRequestDto> Search(long? storeId, IssueRequestStatus? status);
    }
}