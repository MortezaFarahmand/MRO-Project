using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Adjustment.Commands;
using PartManagement.Application.Contracts.Inventory.Adjustment.DTOs;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.Adjustment
{
    public interface IStockAdjustmentApplication 
    {
        OperationResult Create(CreateAdjustmentCommand command);
        OperationResult Confirm(ConfirmAdjustmentCommand command);
        OperationResult Cancel(CancelAdjustmentCommand command);
        List<AdjustmentDto> Search(long? storeId, StockAdjustmentStatus? status);
        AdjustmentDto GetDetails(long id);
    }
}