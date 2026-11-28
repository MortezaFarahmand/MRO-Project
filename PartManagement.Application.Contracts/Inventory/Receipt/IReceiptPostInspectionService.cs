using _0_Framework.Application;

namespace PartManagement.Application.Contracts.Inventory.Receipt
{
    public interface IReceiptPostInspectionService
    {
        /// <summary>
        /// بعد از Approved / Override: پذیرش خط + موجودی + حرکت انبار
        /// </summary>
        OperationResult OnInspectionApproved(long inspectionResultId);

        OperationResult OnInspectionRejected(long inspectionResultId);
    }
}