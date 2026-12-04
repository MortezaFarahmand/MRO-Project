using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Allocation.Commands;
using PartManagement.Application.Contracts.Inventory.Allocation.DTOs;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Allocation
{
    public interface IStockAllocationApplication
    {
        OperationResult Create(CreateAllocationCommand command);
        OperationResult Confirm(ConfirmAllocationCommand command);
        OperationResult Release(ReleaseAllocationCommand command);
        OperationResult Cancel(CancelAllocationCommand command);
        List<AllocationDto> Search(long? storeId, long? workOrderId, StockAllocationStatus? status);
        AllocationDto GetDetails(long id);
    }
}