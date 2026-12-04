using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.StockLevel.Commands;
using PartManagement.Application.Contracts.Inventory.StockLevel.DTOs;

namespace PartManagement.Application.Contracts.Inventory.StockLevel
{
    public interface IPartStoreStockLevelApplication
    {
        OperationResult Create(CreatePartStoreStockLevelCommand command);
        OperationResult Edit(EditPartStoreStockLevelCommand command);
        OperationResult Remove(RemovePartStoreStockLevelCommand command);
        List<PartStoreStockLevelDto> Search(long? storeId, long? partId, bool? isActive);
    }
}
