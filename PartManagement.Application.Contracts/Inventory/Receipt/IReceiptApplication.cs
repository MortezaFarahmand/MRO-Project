using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Receipt.Commands;
using PartManagement.Application.Contracts.Inventory.Receipt.DTOs;
using PartManagement.Application.Contracts.Inventory.Receipt.Queries;

namespace PartManagement.Application.Contracts.Inventory.Receipt
{
    public interface IReceiptApplication
    {
        OperationResult Create(CreateReceiptCommand command);
        OperationResult AddLine(AddReceiptLineCommand command);
        OperationResult StartInspection(StartReceiptInspectionCommand command);
        OperationResult AcceptLine(AcceptReceiptLineCommand command);
        OperationResult RejectLine(RejectReceiptLineCommand command);
        OperationResult Cancel(CancelReceiptCommand command);
        ReceiptDto Get(long id);
        List<ReceiptDto> Search(SearchReceiptQuery query);

        ReceiptDetailsDto GetDetails(long id);
        OperationResult Edit(EditReceiptCommand command);
    }
}